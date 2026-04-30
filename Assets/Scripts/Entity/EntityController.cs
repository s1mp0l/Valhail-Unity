using UnityEngine;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Entity
{
    [RequireComponent(typeof(StatsComponent))]
    [RequireComponent(typeof(FactionComponent))]
    public class EntityController : MonoBehaviour
    {
        [SerializeField] float _destroyDelay = 3f;

        StatsComponent   _stats;
        FactionComponent _faction;
        AIBrain          _brain;
        Animator         _animator;
        EventBus         _eventBus;

        public FactionType Faction  => _faction.Faction;
        public bool        IsAlive  => _stats.IsAlive;

        static readonly int HitHash   = Animator.StringToHash("Hit");
        static readonly int DeathHash = Animator.StringToHash("Death");

        void Start()
        {
            _stats    = GetComponent<StatsComponent>();
            _faction  = GetComponent<FactionComponent>();
            _brain    = GetComponent<AIBrain>();
            _animator = GetComponentInChildren<Animator>();
            _eventBus = ServiceLocator.EventBus;

            _eventBus?.Subscribe<DamageReceivedEvent>(OnDamageReceived);
            _eventBus?.Subscribe<EntityDiedEvent>(OnEntityDied);
        }

        void OnDestroy()
        {
            _eventBus?.Unsubscribe<DamageReceivedEvent>(OnDamageReceived);
            _eventBus?.Unsubscribe<EntityDiedEvent>(OnEntityDied);
        }

        void OnDamageReceived(DamageReceivedEvent evt)
        {
            if (evt.Entity != gameObject) return;
            _animator?.SetTrigger(HitHash);
            _brain?.OnAttackedBy(evt.Attacker);
        }

        void OnEntityDied(EntityDiedEvent evt)
        {
            if (evt.Entity != gameObject) return;
            _animator?.SetTrigger(DeathHash);
            Destroy(gameObject, _destroyDelay);
        }
    }
}
