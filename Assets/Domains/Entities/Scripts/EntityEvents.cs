using UnityEngine;

namespace Valhail.Events
{
    public struct StatsChangedEvent
    {
        public EntityId EntityInstanceId;
        public float Health;
        public float MaxHealth;
        public float Stamina;
        public float MaxStamina;
    }
}
