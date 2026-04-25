using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Inventory
{
    public class HotbarComponent : MonoBehaviour
    {
        public const int SlotCount = 8;

        [Header("Debug — pre-populate slots for testing")]
        [SerializeField] WeaponDebugSlot[] _debugLoadout;

        readonly ItemInstance[] _slots = new ItemInstance[SlotCount];
        EventBus _eventBus;

        public int ActiveSlot { get; private set; } = 0;
        public ItemInstance ActiveItem => _slots[ActiveSlot];

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        void Awake()
        {
            if (_debugLoadout == null) return;
            foreach (var entry in _debugLoadout)
            {
                if (entry.Definition != null && entry.Slot >= 0 && entry.Slot < SlotCount)
                    _slots[entry.Slot] = new ItemInstance(entry.Definition);
            }
        }

        public void SelectSlot(int index)
        {
            if (index < 0 || index >= SlotCount || index == ActiveSlot) return;
            ActiveSlot = index;
            _eventBus.Publish(new HotbarSlotChangedEvent { SlotIndex = index, Item = _slots[index] });
        }

        public void SetSlot(int index, ItemInstance item)
        {
            if (index < 0 || index >= SlotCount) return;
            _slots[index] = item;
            if (index == ActiveSlot)
                _eventBus.Publish(new HotbarSlotChangedEvent { SlotIndex = index, Item = item });
        }

        public ItemInstance GetSlot(int index) =>
            index >= 0 && index < SlotCount ? _slots[index] : null;

        // Exists only to expose WeaponDefinition in the inspector for _debugLoadout
        [System.Serializable]
        public struct WeaponDebugSlot
        {
            public Valhail.Combat.WeaponDefinition Definition;
            [Range(0, SlotCount - 1)] public int Slot;
        }
    }
}
