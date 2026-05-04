using UnityEngine;
using UnityEngine.UI;
using VContainer;
using Valhail.Core;
using Valhail.Entity;
using Valhail.Events;

namespace Valhail.UI
{
    public class PlayerStatsUI : MonoBehaviour
    {
        [SerializeField] Image _healthFill;
        [SerializeField] Image _staminaFill;

        EventBus _eventBus;
        StatsComponent _stats;

        [Inject]
        public void Construct(EventBus eventBus, StatsComponent stats)
        {
            _eventBus = eventBus;
            _stats    = stats;
        }

        void OnEnable()
        {
            _eventBus ??= ServiceLocator.EventBus;
            _eventBus?.Subscribe<StatsChangedEvent>(OnStatsChanged);
            if (_stats != null)
                Refresh(_stats.Health, _stats.MaxHealth, _stats.Stamina, _stats.MaxStamina);
        }

        void OnDisable()
        {
            _eventBus?.Unsubscribe<StatsChangedEvent>(OnStatsChanged);
        }

        void Start()
        {
            // Subscribe handled in OnEnable
        }

        void OnDestroy()
        {
            // Unsubscribe handled in OnDisable
        }

        void OnStatsChanged(StatsChangedEvent evt)
        {
            if (evt.EntityInstanceId != _stats.gameObject.GetEntityId()) return;
            Refresh(evt.Health, evt.MaxHealth, evt.Stamina, evt.MaxStamina);
        }

        void Refresh(float health, float maxHealth, float stamina, float maxStamina)
        {
            if (_healthFill != null)
            {
                _healthFill.fillAmount = maxHealth > 0f ? health / maxHealth : 0f;
                _healthFill.color = Color.red;
            }

            if (_staminaFill != null)
            {
                _staminaFill.fillAmount = maxStamina > 0f ? stamina / maxStamina : 0f;
            }
        }
    }
}
