using UnityEngine;

namespace Valhail.Inventory
{
    public enum ItemType { Weapon, Tool, Armor, Resource, Consumable, BuildingPiece }

    [CreateAssetMenu(fileName = "Item_New", menuName = "Valhail/Inventory/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        public string DisplayName;
        public Sprite Icon;
        public ItemType Type;
        [Min(0f)] public float Weight;
        [Min(1)] public int MaxStackSize = 1;
        public bool HasDurability;
        [Min(0f)] public float MaxDurability = 100f;
    }
}
