using UnityEngine;
using Valhail.Inventory;

namespace Valhail.Events
{
    public struct InventoryChangedEvent
    {
        public EntityId EntityInstanceId;
    }

    public struct ItemEquippedEvent
    {
        public EntityId EntityInstanceId;
        public EquipmentSlot Slot;
        public ItemInstance Item;
    }

    public struct HotbarSlotChangedEvent
    {
        public int SlotIndex;
        public ItemInstance Item;
    }
}
