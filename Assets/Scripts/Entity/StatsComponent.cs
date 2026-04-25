using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Entity
{
    public class StatsComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] EntityDefinition _definition;

        EventBus _eventBus;

        public float MaxHealth => _definition.MaxHealth;
        public float MaxStamina => _definition.MaxStamina;
        public float Health { get; private set; }
        public float Stamina { get; private set; }
        public bool IsAlive => Health > 0f;

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        void Awake()
        {
            if (_definition == null)
            {
                Debug.LogError($"[StatsComponent] EntityDefinition not assigned on '{gameObject.name}'. " +
                    "Create one via Assets/Data/Entities and assign it in the Inspector.", this);
                return;
            }
            Health = _definition.MaxHealth;
            Stamina = _definition.MaxStamina;
        }

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;

            Health = Mathf.Max(0f, Health - info.Amount);
            _eventBus.Publish(new DamageReceivedEvent
            {
                Entity = gameObject,
                Amount = info.Amount,
                RemainingHealth = Health
            });

            if (!IsAlive)
                _eventBus.Publish(new EntityDiedEvent { Entity = gameObject, Position = transform.position });
        }

        public void Heal(float amount) =>
            Health = Mathf.Min(MaxHealth, Health + amount);

        public void UseStamina(float amount) =>
            Stamina = Mathf.Max(0f, Stamina - amount);

        public void RegenerateStamina(float amount) =>
            Stamina = Mathf.Min(MaxStamina, Stamina + amount);
    }
}
