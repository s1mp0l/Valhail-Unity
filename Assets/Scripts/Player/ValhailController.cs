using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class ValhailController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2.5f;
    [SerializeField] private float runSpeed = 5.5f;
    [SerializeField] private float rotationSmoothTime = 0.12f;

    [Header("Jump")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -15f;
    [SerializeField] private float jumpPrepTime = 0.3f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private CharacterController _controller;
    private Animator _animator;

    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private bool _isSprinting;
    private bool _jumpQueued;
    private bool _attackQueued;
    private bool _attack360Queued;
    private bool _isAttacking;

    private float _verticalVelocity;
    private float _rotationVelocity;
    private float _jumpPrepTimer = -1f;

    private static readonly int SpeedHash       = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash  = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash        = Animator.StringToHash("Jump");
    private static readonly int AttackHash      = Animator.StringToHash("Attack");
    private static readonly int Attack360Hash   = Animator.StringToHash("Attack360");

    public Vector2 LookInput => _lookInput;
    private bool IsGrounded => _controller.isGrounded;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _animator   = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        ApplyGravityAndJump();
        HandleMovement();
        UpdateAnimator();
    }

    private void ApplyGravityAndJump()
    {
        if (IsGrounded && _verticalVelocity < 0f)
            _verticalVelocity = -2f;

        if (_jumpQueued)
        {
            if (IsGrounded && !_isAttacking && _jumpPrepTimer < 0f)
            {
                _animator?.SetTrigger(JumpHash);
                _jumpPrepTimer = jumpPrepTime;
            }
            _jumpQueued = false;
        }

        if (_jumpPrepTimer >= 0f)
        {
            _jumpPrepTimer -= Time.deltaTime;
            if (_jumpPrepTimer < 0f)
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        _verticalVelocity += gravity * Time.deltaTime;
    }

    private void HandleMovement()
    {
        bool isLocked = _isAttacking || _jumpPrepTimer >= 0f;
        float targetSpeed = _moveInput == Vector2.zero || isLocked ? 0f
            : _isSprinting ? runSpeed
            : walkSpeed;

        if (_moveInput != Vector2.zero && !isLocked)
        {
            float targetAngle = Mathf.Atan2(_moveInput.x, _moveInput.y) * Mathf.Rad2Deg;
            if (cameraTransform != null)
                targetAngle += cameraTransform.eulerAngles.y;

            float smoothAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle,
                ref _rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothAngle, 0f);
        }

        Vector3 horizontalMove = transform.forward * targetSpeed;
        _controller.Move((horizontalMove + Vector3.up * _verticalVelocity) * Time.deltaTime);
    }

    private void UpdateAnimator()
    {
        if (_animator == null) return;

        if (_isAttacking)
        {
            bool inAttack = _animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") ||
                (_animator.IsInTransition(0) && _animator.GetNextAnimatorStateInfo(0).IsTag("Attack"));
            if (!inAttack)
                _isAttacking = false;
        }

        // 0 = idle, 1 = walk, 2 = run
        float speed = _moveInput == Vector2.zero ? 0f : (_isSprinting ? 2f : 1f);
        _animator.SetFloat(SpeedHash, speed, 0.1f, Time.deltaTime);
        _animator.SetBool(IsGroundedHash, IsGrounded);

        if (!_isAttacking)
        {
            if (_attackQueued)
            {
                _animator.SetTrigger(AttackHash);
                _isAttacking = true;
            }
            else if (_attack360Queued)
            {
                _animator.SetTrigger(Attack360Hash);
                _isAttacking = true;
            }
        }

        _attackQueued    = false;
        _attack360Queued = false;
    }

    // ── Input System callbacks (PlayerInput → SendMessages) ──────────────────

    private void OnMove(InputValue value)      => _moveInput     = value.Get<Vector2>();
    private void OnLook(InputValue value)      => _lookInput     = value.Get<Vector2>();
    private void OnSprint(InputValue value)    => _isSprinting   = value.isPressed;
    private void OnJump(InputValue value)      { if (value.isPressed) _jumpQueued      = true; }
    private void OnAttack(InputValue value)    { if (value.isPressed) _attackQueued    = true; }
    private void OnAttack360(InputValue value) { if (value.isPressed) _attack360Queued = true; }
}
