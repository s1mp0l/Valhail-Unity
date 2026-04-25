using Valhail.Inventory;

namespace Valhail.Events
{
    public struct InventoryChangedEvent
    {
        public int EntityInstanceId;
    }

    public struct ItemEquippedEvent
    {
        public int EntityInstanceId;
        public EquipmentSlot Slot;
        public ItemInstance Item;
    }

    public struct HotbarSlotChangedEvent
    {
        public int SlotIndex;
        public ItemInstance Item;
    }
}
