using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Inventory
{
    public class EquipmentComponent : MonoBehaviour
    {
        readonly Dictionary<EquipmentSlot, ItemInstance> _equipped = new();
        EventBus _eventBus;

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        public ItemInstance GetEquipped(EquipmentSlot slot) =>
            _equipped.GetValueOrDefault(slot);

        public void Equip(ItemInstance item, EquipmentSlot slot)
        {
            _equipped[slot] = item;
            _eventBus.Publish(new ItemEquippedEvent
            {
                EntityInstanceId = gameObject.GetInstanceID(),
                Slot = slot,
                Item = item
            });
        }

        public void Unequip(EquipmentSlot slot)
        {
            if (!_equipped.ContainsKey(slot)) return;
            _equipped.Remove(slot);
            _eventBus.Publish(new ItemEquippedEvent
            {
                EntityInstanceId = gameObject.GetInstanceID(),
                Slot = slot,
                Item = null
            });
        }
    }
}
