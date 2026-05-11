using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;
using Valhail.Inventory;

namespace Valhail.UI
{
    public class HotbarUI : MonoBehaviour
    {
        [SerializeField] HotbarSlotUI[] _slots;

        HotbarComponent _hotbar;
        EventBus _eventBus;

        [Inject]
        public void Construct(EventBus eventBus, HotbarComponent hotbar)
        {
            _eventBus = eventBus;
            _hotbar   = hotbar;
        }

        void Start()
        {
            _eventBus.Subscribe<HotbarSlotChangedEvent>(OnHotbarChanged);
            Refresh();
        }

        void OnDestroy() =>
            _eventBus?.Unsubscribe<HotbarSlotChangedEvent>(OnHotbarChanged);

        void OnHotbarChanged(HotbarSlotChangedEvent _) => Refresh();

        void Refresh()
        {
            for (int i = 0; i < _slots.Length && i < HotbarComponent.SlotCount; i++)
                _slots[i].Refresh(_hotbar.GetSlot(i), i == _hotbar.ActiveSlot);
        }
    }
}
