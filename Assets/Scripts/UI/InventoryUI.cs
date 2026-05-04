using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;
using Valhail.Core;
using Valhail.Events;
using Valhail.Inventory;

namespace Valhail.UI
{
    public class InventoryUI : MonoBehaviour
    {
        [SerializeField] GameObject _panel;
        [SerializeField] ItemSlotUI[] _slots;

        InventoryComponent _inventory;
        EventBus _eventBus;

        public bool IsOpen => _panel != null && _panel.activeSelf;

        [Inject]
        public void Construct(EventBus eventBus, InventoryComponent inventory)
        {
            _eventBus  = eventBus;
            _inventory = inventory;
        }

        void Awake() => _panel?.SetActive(false);

        void Start()
        {
            _eventBus.Subscribe<InventoryChangedEvent>(OnInventoryChanged);
        }

        void OnDestroy() =>
            _eventBus?.Unsubscribe<InventoryChangedEvent>(OnInventoryChanged);

        void Update()
        {
            if (Keyboard.current?.iKey.wasPressedThisFrame == true)
                Toggle();
        }

        public void Toggle()
        {
            if (_panel == null) return;
            _panel.SetActive(!_panel.activeSelf);
            if (_panel.activeSelf) Refresh();
            Cursor.lockState = _panel.activeSelf ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible   = _panel.activeSelf;
        }

        void OnInventoryChanged(InventoryChangedEvent evt)
        {
            if (evt.EntityInstanceId != _inventory.gameObject.GetEntityId()) return;
            if (IsOpen) Refresh();
        }

        void Refresh()
        {
            var items = _inventory.GetItems();
            for (int i = 0; i < _slots.Length; i++)
                _slots[i].Refresh(i < items.Count ? items[i] : null);
        }
    }
}
