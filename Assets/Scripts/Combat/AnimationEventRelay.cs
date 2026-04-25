using UnityEngine;

namespace Valhail.Combat
{
    // Lives on the same GameObject as the Animator (model child).
    // Animation clips call OnHitboxOpen / OnHitboxClose via Animation Events.
    public class AnimationEventRelay : MonoBehaviour
    {
        CombatComponent _combat;

        void Awake() => _combat = GetComponentInParent<CombatComponent>();

        public void OnHitboxOpen()  => _combat?.OpenHitbox();
        public void OnHitboxClose() => _combat?.CloseHitbox();
    }
}
