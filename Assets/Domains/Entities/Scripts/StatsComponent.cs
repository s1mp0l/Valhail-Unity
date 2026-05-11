using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Entity
{
    public class StatsComponent : MonoBehaviour, IDamageable
    {
        [SerializeField] EntityDefinition _definition;
        [SerializeField] float _staminaRegenRate = 5f;

        EventBus _eventBus;

        public float MaxHealth  => _definition.MaxHealth;
        public float MaxStamina => _definition.MaxStamina;
        public float Health  { get; private set; }
        public float Stamina { get; private set; }
        public bool IsAlive => Health > 0f;

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        void Start()
        {
            // Fallback for entities not registered with VContainer (enemies, NPCs)
            _eventBus ??= ServiceLocator.EventBus;
        }

        float _lastNotifiedHealth;
        float _lastNotifiedStamina;

        void Awake()
        {
            if (_definition == null)
            {
                Debug.LogError($"[StatsComponent] EntityDefinition not assigned on '{gameObject.name}'. " +
                    "Create one via Assets/Data/Entities and assign it in the Inspector.", this);
                return;
            }
            Health  = _definition.MaxHealth;
            Stamina = _definition.MaxStamina;
            _lastNotifiedHealth = Health;
            _lastNotifiedStamina = Stamina;
        }

        void Update()
        {
            if (Stamina < MaxStamina)
            {
                Stamina = Mathf.Min(MaxStamina, Stamina + _staminaRegenRate * Time.deltaTime);
                
                // Only notify if there's a visible change (e.g. > 0.5%)
                if (Mathf.Abs(Stamina - _lastNotifiedStamina) > MaxStamina * 0.005f)
                {
                    NotifyChanged();
                }
            }
        }

        public void TakeDamage(DamageInfo info)
        {
            if (!IsAlive) return;

            Health = Mathf.Max(0f, Health - info.Amount);

            _eventBus?.Publish(new DamageReceivedEvent
            {
                Entity          = gameObject,
                Attacker        = info.Source,
                Amount          = info.Amount,
                RemainingHealth = Health
            });
            NotifyChanged();

            if (!IsAlive)
                _eventBus?.Publish(new EntityDiedEvent { Entity = gameObject, Position = transform.position });
        }

        public void Heal(float amount)
        {
            Health = Mathf.Min(MaxHealth, Health + amount);
            NotifyChanged();
        }

        public void UseStamina(float amount)
        {
            Stamina = Mathf.Max(0f, Stamina - amount);
            NotifyChanged();
        }

        public void RegenerateStamina(float amount)
        {
            Stamina = Mathf.Min(MaxStamina, Stamina + amount);
            NotifyChanged();
        }

        void NotifyChanged()
        {
            _lastNotifiedHealth = Health;
            _lastNotifiedStamina = Stamina;
            
            _eventBus?.Publish(new StatsChangedEvent
            {
                EntityInstanceId = gameObject.GetEntityId(),
                Health     = Health,
                MaxHealth  = MaxHealth,
                Stamina    = Stamina,
                MaxStamina = MaxStamina
            });
        }
    }
}
