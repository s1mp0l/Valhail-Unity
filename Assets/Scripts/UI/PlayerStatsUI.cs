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

        void Start()
        {
            _eventBus.Subscribe<StatsChangedEvent>(OnStatsChanged);
            Refresh(_stats.Health, _stats.MaxHealth, _stats.Stamina, _stats.MaxStamina);
        }

        void OnDestroy() =>
            _eventBus?.Unsubscribe<StatsChangedEvent>(OnStatsChanged);

        void OnStatsChanged(StatsChangedEvent evt) =>
            Refresh(evt.Health, evt.MaxHealth, evt.Stamina, evt.MaxStamina);

        void Refresh(float health, float maxHealth, float stamina, float maxStamina)
        {
            if (_healthFill != null)
                _healthFill.fillAmount = maxHealth > 0f ? health / maxHealth : 0f;
            if (_staminaFill != null)
                _staminaFill.fillAmount = maxStamina > 0f ? stamina / maxStamina : 0f;
        }
    }
}
