using System.Collections.Generic;

namespace Valhail.Inventory
{
    public interface IInventory
    {
        bool AddItem(ItemInstance item);
        bool RemoveItem(ItemDefinition definition, int amount);
        bool HasItem(ItemDefinition definition, int amount = 1);
        IReadOnlyList<ItemInstance> GetItems();
        int Capacity { get; }
    }
}
