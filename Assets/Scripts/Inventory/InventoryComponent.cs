using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;

namespace Valhail.Inventory
{
    public class InventoryComponent : MonoBehaviour, IInventory
    {
        [SerializeField] int _capacity = 24;

        [Header("Debug — pre-populate inventory for testing")]
        [SerializeField] ItemDefinition[] _debugItems;

        readonly List<ItemInstance> _items = new();
        EventBus _eventBus;

        public int Capacity => _capacity;

        [Inject]
        public void Construct(EventBus eventBus) => _eventBus = eventBus;

        void Awake()
        {
            if (_debugItems == null) return;
            foreach (var def in _debugItems)
            {
                if (def != null) _items.Add(new ItemInstance(def));
            }
        }

        public bool AddItem(ItemInstance item)
        {
            if (item == null || item.IsEmpty) return false;

            if (item.Definition.MaxStackSize > 1)
            {
                var existing = _items.FirstOrDefault(i =>
                    i.Definition == item.Definition && i.Quantity < i.Definition.MaxStackSize);
                if (existing != null)
                {
                    int space = existing.Definition.MaxStackSize - existing.Quantity;
                    int toAdd = Mathf.Min(space, item.Quantity);
                    existing.Quantity += toAdd;
                    item.Quantity -= toAdd;
                    NotifyChanged();
                    if (item.IsEmpty) return true;
                }
            }

            if (_items.Count >= _capacity) return false;
            _items.Add(item);
            NotifyChanged();
            return true;
        }

        public bool RemoveItem(ItemDefinition definition, int amount)
        {
            if (!HasItem(definition, amount)) return false;

            int remaining = amount;
            for (int i = _items.Count - 1; i >= 0 && remaining > 0; i--)
            {
                if (_items[i].Definition != definition) continue;
                int remove = Mathf.Min(_items[i].Quantity, remaining);
                _items[i].Quantity -= remove;
                remaining -= remove;
                if (_items[i].IsEmpty) _items.RemoveAt(i);
            }

            NotifyChanged();
            return true;
        }

        public bool HasItem(ItemDefinition definition, int amount = 1) =>
            _items.Where(i => i.Definition == definition).Sum(i => i.Quantity) >= amount;

        public IReadOnlyList<ItemInstance> GetItems() => _items;

        void NotifyChanged() =>
            _eventBus?.Publish(new InventoryChangedEvent { EntityInstanceId = gameObject.GetInstanceID() });
    }
}
