using UnityEngine;

namespace Valhail.Entity
{
    public class FactionComponent : MonoBehaviour
    {
        [SerializeField] FactionType _faction;

        public FactionType Faction => _faction;
    }
}
