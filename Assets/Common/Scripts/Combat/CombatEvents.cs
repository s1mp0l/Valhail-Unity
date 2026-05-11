using UnityEngine;

namespace Valhail.Events
{
    public struct DamageReceivedEvent
    {
        public GameObject Entity;
        public GameObject Attacker;
        public float Amount;
        public float RemainingHealth;
    }

    public struct EntityDiedEvent
    {
        public GameObject Entity;
        public Vector3 Position;
    }
}
