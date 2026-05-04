using UnityEngine;
using UnityEngine.InputSystem;
using Valhail.Combat;
using Valhail.Entity;
using Valhail.Inventory;

namespace Valhail.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    [RequireComponent(typeof(StatsComponent))]
    [RequireComponent(typeof(CombatComponent))]
    [RequireComponent(typeof(InventoryComponent))]
    [RequireComponent(typeof(HotbarComponent))]
    [RequireComponent(typeof(EquipmentComponent))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float _walkSpeed = 2.5f;
        [SerializeField] float _runSpeed = 5.5f;
        [SerializeField] float _rotationSmoothTime = 0.12f;
        [SerializeField] float _sprintStaminaCost = 15f;

        [Header("Jump")]
        [SerializeField] float _jumpHeight = 1.2f;
        [SerializeField] float _gravity = -15f;
        [SerializeField] float _jumpPrepTime = 0.3f;
        [SerializeField] float _jumpStaminaCost = 10f;

        [Header("References")]
        [SerializeField] Transform _cameraTransform;

        CharacterController _controller;
        Animator _animator;
        CombatComponent _combat;
        HotbarComponent _hotbar;
        StatsComponent _stats;

        static readonly Key[] HotbarKeys =
        {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
            Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8
        };

        Vector2 _moveInput;
        bool _isSprinting;
        bool _jumpQueued;
        float _verticalVelocity;
        float _rotationVelocity;
        float _jumpPrepTimer = -1f;

        static readonly int SpeedHash      = Animator.StringToHash("Speed");
        static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        static readonly int JumpHash       = Animator.StringToHash("Jump");

        public Vector2 LookInput { get; private set; }

        bool IsGrounded => _controller.isGrounded;

        void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _animator   = GetComponentInChildren<Animator>();
            _combat     = GetComponent<CombatComponent>();
            _hotbar     = GetComponent<HotbarComponent>();
            _stats      = GetComponent<StatsComponent>();
        }

        void Update()
        {
            ApplyGravityAndJump();
            HandleMovement();
            UpdateAnimator();
            HandleHotbarInput();
        }

        void ApplyGravityAndJump()
        {
            if (IsGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (_jumpQueued)
            {
                bool hasStamina = _stats == null || _stats.Stamina >= _jumpStaminaCost;
                if (IsGrounded && !_combat.IsAttacking && _jumpPrepTimer < 0f && hasStamina)
                {
                    _animator?.SetTrigger(JumpHash);
                    _jumpPrepTimer = _jumpPrepTime;
                    _stats?.UseStamina(_jumpStaminaCost);
                }
                _jumpQueued = false;
            }

            if (_jumpPrepTimer >= 0f)
            {
                _jumpPrepTimer -= Time.deltaTime;
                if (_jumpPrepTimer < 0f)
                    _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }

            _verticalVelocity += _gravity * Time.deltaTime;
        }

        void HandleMovement()
        {
            bool isLocked = _combat.IsAttacking || _jumpPrepTimer >= 0f;

            // Check stamina for sprinting
            if (_isSprinting && _stats != null && _stats.Stamina <= 0f)
                _isSprinting = false;

            float targetSpeed = _moveInput == Vector2.zero || isLocked ? 0f
                : _isSprinting ? _runSpeed
                : _walkSpeed;

            if (_isSprinting && _moveInput != Vector2.zero && !isLocked)
            {
                _stats?.UseStamina(_sprintStaminaCost * Time.deltaTime);
            }

            if (_moveInput != Vector2.zero && !isLocked)
            {
                float targetAngle = Mathf.Atan2(_moveInput.x, _moveInput.y) * Mathf.Rad2Deg;
                if (_cameraTransform != null)
                    targetAngle += _cameraTransform.eulerAngles.y;

                float smoothAngle = Mathf.SmoothDampAngle(
                    transform.eulerAngles.y, targetAngle,
                    ref _rotationVelocity, _rotationSmoothTime);
                transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
            }

            Vector3 move = transform.forward * targetSpeed + Vector3.up * _verticalVelocity;
            _controller.Move(move * Time.deltaTime);
        }

        void UpdateAnimator()
        {
            if (_animator == null) return;
            float speed = _moveInput == Vector2.zero ? 0f : (_isSprinting ? 2f : 1f);
            _animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
            _animator.SetBool(IsGroundedHash, IsGrounded);
        }

        void HandleHotbarInput()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            for (int i = 0; i < HotbarKeys.Length; i++)
                if (keyboard[HotbarKeys[i]].wasPressedThisFrame)
                    _hotbar.SelectSlot(i);

            float scroll = Mouse.current?.scroll.ReadValue().y ?? 0f;
            if (scroll > 0f)
                _hotbar.SelectSlot((_hotbar.ActiveSlot - 1 + HotbarComponent.SlotCount) % HotbarComponent.SlotCount);
            else if (scroll < 0f)
                _hotbar.SelectSlot((_hotbar.ActiveSlot + 1) % HotbarComponent.SlotCount);
        }

        // ── Input System callbacks (PlayerInput → SendMessages) ─────────────

        void OnMove(InputValue value)      => _moveInput   = value.Get<Vector2>();
        void OnLook(InputValue value)      => LookInput    = value.Get<Vector2>();
        void OnSprint(InputValue value)    => _isSprinting = value.isPressed;
        void OnJump(InputValue value)      { if (value.isPressed) _jumpQueued = true; }
        void OnAttack(InputValue value)    { if (value.isPressed) _combat.QueueAttack(); }
        void OnAttack360(InputValue value) { if (value.isPressed) _combat.QueueAttack360(); }
    }
}
