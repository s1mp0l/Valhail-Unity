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
        [Header("Default weapon (unarmed fallback)")]
        [SerializeField] WeaponDefinition _defaultWeapon;

        [Header("References")]
        [SerializeField] HitboxComponent _fallbackHitbox;

        Animator _animator;
        StatsComponent _stats;
        EventBus _eventBus;
        WeaponHolder _weaponHolder;
        WeaponDefinition _weapon;

        bool _attackQueued;
        bool _attack360Queued;

        public bool IsAttacking { get; private set; }

        static readonly int AttackHash    = Animator.StringToHash("Attack");
        static readonly int Attack360Hash = Animator.StringToHash("Attack360");

        [Inject]
        public void Construct(EventBus eventBus, WeaponHolder weaponHolder = null)
        {
            _eventBus     = eventBus;
            _weaponHolder = weaponHolder;
        }

        void Awake()
        {
            _animator = GetComponentInChildren<Animator>();
            _stats    = GetComponent<StatsComponent>();
            _weapon   = _defaultWeapon;
            
            // Try to find a hitbox if none assigned
            if (_fallbackHitbox == null)
                _fallbackHitbox = GetComponentInChildren<HitboxComponent>();
        }

        void Start()
        {
            _eventBus?.Subscribe<HotbarSlotChangedEvent>(OnHotbarSlotChanged);
            
            // If we have a default weapon and no hotbar (or just as initialization), equip it
            if (_weaponHolder != null && _defaultWeapon != null)
            {
                _weaponHolder.EquipWeapon(_defaultWeapon);
            }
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
            var hitbox = _weaponHolder?.CurrentHitbox ?? _fallbackHitbox;
            if (hitbox == null) return;

            hitbox.Activate(new DamageInfo
            {
                Amount    = _weapon != null ? _weapon.Damage        : 10f,
                Type      = _weapon != null ? _weapon.DamageType    : DamageType.Physical,
                Knockback = _weapon != null ? _weapon.KnockbackForce : 0f,
                Source    = gameObject
            });
        }

        public void CloseHitbox()
        {
            _weaponHolder?.CurrentHitbox?.Deactivate();
            _fallbackHitbox?.Deactivate();
        }

        void TrackAttackState()
        {
            if (!IsAttacking) return;

            bool inAttack = _animator.GetCurrentAnimatorStateInfo(0).IsTag("Attack") ||
                (_animator.IsInTransition(0) && _animator.GetNextAnimatorStateInfo(0).IsTag("Attack"));

            if (!inAttack)
            {
                IsAttacking = false;
                CloseHitbox();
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
            }
            else if (_attack360Queued && CanAttack())
            {
                _animator.SetTrigger(Attack360Hash);
                IsAttacking = true;
                ConsumeStamina();
            }

            _attackQueued = _attack360Queued = false;
        }

        bool CanAttack()
        {
            float cost = _weapon != null ? _weapon.StaminaCost : 10f; // Default 10 for unarmed
            return _stats == null || _stats.Stamina >= cost;
        }

        void ConsumeStamina()
        {
            if (_stats == null) return;
            float cost = _weapon != null ? _weapon.StaminaCost : 10f;
            _stats.UseStamina(cost);
        }
        }
        }
