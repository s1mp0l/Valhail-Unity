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

        [Inject]
        public void Construct(EventBus eventBus, HotbarComponent hotbar)
        {
            _eventBus = eventBus;
            _hotbar   = hotbar;
        }

        void Start()
        {
            _eventBus.Subscribe<HotbarSlotChangedEvent>(OnHotbarChanged);
            EquipWeapon(_hotbar.ActiveItem?.Definition as WeaponDefinition);
        }

        void OnDestroy() =>
            _eventBus?.Unsubscribe<HotbarSlotChangedEvent>(OnHotbarChanged);

        void OnHotbarChanged(HotbarSlotChangedEvent evt) =>
            EquipWeapon(evt.Item?.Definition as WeaponDefinition);

        void EquipWeapon(WeaponDefinition def)
        {
            if (_currentWeaponGO != null)
            {
                Destroy(_currentWeaponGO);
                _currentWeaponGO = null;
            }

            if (def?.Prefab == null || _handBone == null) return;

            _currentWeaponGO = Instantiate(def.Prefab, _handBone);
            _currentWeaponGO.transform.SetLocalPositionAndRotation(
                def.GripOffset,
                Quaternion.Euler(def.GripRotation));
        }
    }
}
