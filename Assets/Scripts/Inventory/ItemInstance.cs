using System;

namespace Valhail.Inventory
{
    [Serializable]
    public class ItemInstance
    {
        public ItemDefinition Definition;
        public int Quantity;
        public float Durability;

        public bool IsEmpty => Quantity <= 0;

        public ItemInstance(ItemDefinition definition, int quantity = 1)
        {
            Definition = definition;
            Quantity = quantity;
            Durability = definition.MaxDurability;
        }
    }
}
