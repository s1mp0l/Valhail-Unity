using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Entity;
using Valhail.Events;
using Valhail.Inventory;

namespace Valhail.Combat
{
    public class CombatComponent : MonoBehaviour
    {
        [Header("Default weapon (overridden at runtime by hotbar)")]
        [SerializeField] WeaponDefinition _defaultWeapon;
        [SerializeField] HitboxComponent _hitbox;

        [Header("Hitbox Timing (fallback — override with Animation Events)")]
        [Tooltip("Seconds after attack starts before hitbox opens.")]
        [SerializeField] float _hitboxDelay    = 0.2f;
        [Tooltip("How long the hitbox stays open.")]
        [SerializeField] float _hitboxDuration = 0.3f;

        Animator _animator;
        StatsComponent _stats;
        EventBus _eventBus;
        WeaponDefinition _weapon;

        bool _attackQueued;
        bool _attack360Queued;
        bool _usingTimerHitbox;

        public bool IsAttacking { get; private set; }

        static readonly int AttackHash    = Animator.StringToHash("Attack");
        static readonly int Attack360Hash = Animator.StringToHash("Attack360");

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            _stats    = GetComponent<StatsComponent>();
            _weapon   = _defaultWeapon;
        }

        void Start()
        {
            _eventBus?.Subscribe<HotbarSlotChangedEvent>(OnHotbarSlotChanged);
        }

        void OnDestroy()
        {
            _eventBus?.Unsubscribe<HotbarSlotChangedEvent>(OnHotbarSlotChanged);
        }

        void OnHotbarSlotChanged(HotbarSlotChangedEvent evt)
        {
            _weapon = evt.Item?.Definition as WeaponDefinition;
        }

        void Update()
        {
            TrackAttackState();
            TryExecuteQueuedAttack();
        }

        public void QueueAttack()    => _attackQueued    = true;
        public void QueueAttack360() => _attack360Queued = true;

        // Called by AnimationEventRelay from animation clips
        public void OpenHitbox()
        {
            if (_hitbox == null) return;
            _hitbox.Activate(new DamageInfo
            {
                Amount    = _weapon != null ? _weapon.Damage : 10f,
                Type      = _weapon != null ? _weapon.DamageType : DamageType.Physical,
                Knockback = _weapon != null ? _weapon.KnockbackForce : 0f,
                Source    = gameObject
            });
        }

        public void CloseHitbox() => _hitbox?.Deactivate();

        void TrackAttackState()
        {
            if (!IsAttacking) return;

            bool inAttack = _animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") ||
                (_animator.IsInTransition(0) && _animator.GetNextAnimatorStateInfo(0).IsTag("Attack"));

            if (!inAttack)
            {
                IsAttacking = false;
                _hitbox?.Deactivate();
            }
        }

        void TryExecuteQueuedAttack()
        {
            if (IsAttacking)
            {
                _attackQueued = _attack360Queued = false;
                return;
            }

            if (_attackQueued && CanAttack())
            {
                _animator.SetTrigger(AttackHash);
                IsAttacking = true;
                ConsumeStamina();
                StartTimerHitbox();
            }
            else if (_attack360Queued && CanAttack())
            {
                _animator.SetTrigger(Attack360Hash);
                IsAttacking = true;
                ConsumeStamina();
                StartTimerHitbox();
            }

            _attackQueued = _attack360Queued = false;
        }

        bool CanAttack()
        {
            float cost = _weapon != null ? _weapon.StaminaCost : 0f;
            return _stats == null || _stats.Stamina >= cost;
        }

        void ConsumeStamina()
        {
            if (_stats != null && _weapon != null)
                _stats.UseStamina(_weapon.StaminaCost);
        }

        // Fallback: open hitbox on a timer when no Animation Events are set up.
        // Once you add OnHitboxOpen/OnHitboxClose Animation Events to the attack clips,
        // remove the StartTimerHitbox() calls — the relay will drive timing instead.
        void StartTimerHitbox()
        {
            if (_hitbox == null) return;
            StopAllCoroutines();
            StartCoroutine(TimerHitboxRoutine());
        }

        System.Collections.IEnumerator TimerHitboxRoutine()
        {
            _usingTimerHitbox = true;
            yield return new WaitForSeconds(_hitboxDelay);
            OpenHitbox();
            yield return new WaitForSeconds(_hitboxDuration);
            CloseHitbox();
            _usingTimerHitbox = false;
        }
    }
}
