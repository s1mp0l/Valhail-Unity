using UnityEngine;
using VContainer;
using Valhail.Core;
using Valhail.Events;
using Valhail.Inventory;

namespace Valhail.Combat
{
    public class WeaponHolder : MonoBehaviour
    {
        [SerializeField] Transform _handBone;

        EventBus _eventBus;
        HotbarComponent _hotbar;
        GameObject _currentWeaponGO;

        public HitboxComponent CurrentHitbox { get; private set; }

        [Inject]
        public void Construct(EventBus eventBus, HotbarComponent hotbar = null)
        {
            _eventBus = eventBus;
            _hotbar   = hotbar;
        }

        void Start()
        {
            if (_eventBus != null)
                _eventBus.Subscribe<HotbarSlotChangedEvent>(OnHotbarChanged);
                
            if (_hotbar != null)
                EquipWeapon(_hotbar.ActiveItem?.Definition as WeaponDefinition);
        }

        void OnDestroy() =>
            _eventBus?.Unsubscribe<HotbarSlotChangedEvent>(OnHotbarChanged);

        void OnHotbarChanged(HotbarSlotChangedEvent evt) =>
            EquipWeapon(evt.Item?.Definition as WeaponDefinition);

        public void EquipWeapon(WeaponDefinition def)
        {
            if (_currentWeaponGO != null)
            {
                Destroy(_currentWeaponGO);
                _currentWeaponGO = null;
                CurrentHitbox = null;
            }

            if (def?.Prefab == null || _handBone == null) return;

            _currentWeaponGO = Instantiate(def.Prefab, _handBone);
            _currentWeaponGO.transform.SetLocalPositionAndRotation(
                def.GripOffset,
                Quaternion.Euler(def.GripRotation));

            CurrentHitbox = _currentWeaponGO.GetComponentInChildren<HitboxComponent>()
                         ?? CreateHitbox(_currentWeaponGO.transform, def);
        }

        // Creates a fallback hitbox when the prefab has no HitboxComponent.
        // Add a properly-sized HitboxComponent child to each weapon prefab to override this.
        static HitboxComponent CreateHitbox(Transform weaponRoot, WeaponDefinition def)
        {
            var go = new GameObject("Hitbox");
            go.transform.SetParent(weaponRoot, false);

            var col = go.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size   = def.HitboxSize;
            col.center = def.HitboxOffset;

            return go.AddComponent<HitboxComponent>();
        }
    }
}
