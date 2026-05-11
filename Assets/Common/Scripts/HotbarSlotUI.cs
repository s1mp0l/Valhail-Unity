using TMPro;
using UnityEngine;
using Valhail.Inventory;

namespace Valhail.UI
{
    public class HotbarSlotUI : ItemSlotUI
    {
        [SerializeField] GameObject _activeHighlight;
        [SerializeField] TMP_Text _keyLabel;

        void Start()
        {
            // Find our index from parent to set the key label (1–8)
            if (_keyLabel != null)
                _keyLabel.text = (transform.GetSiblingIndex() + 1).ToString();
        }

        public void Refresh(ItemInstance item, bool isActive)
        {
            base.Refresh(item);
            if (_activeHighlight != null)
                _activeHighlight.SetActive(isActive);
        }
    }
}
