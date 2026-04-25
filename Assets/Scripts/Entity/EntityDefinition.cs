using UnityEngine;

namespace Valhail.Entity
{
    [CreateAssetMenu(fileName = "Entity_New", menuName = "Valhail/Entity/Entity Definition")]
    public class EntityDefinition : ScriptableObject
    {
        public string DisplayName;
        public FactionType Faction;
        [Min(0f)] public float MaxHealth = 100f;
        [Min(0f)] public float MaxStamina = 100f;
        [Min(0f)] public float MoveSpeed = 5f;
    }
}
