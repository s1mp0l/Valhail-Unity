using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Valhail.Inventory;

namespace Valhail.UI
{
    public class ItemSlotUI : MonoBehaviour
    {
        [SerializeField] protected Image _icon;
        [SerializeField] protected TMP_Text _quantityText;
        [SerializeField] protected GameObject _emptyOverlay;

        public virtual void Refresh(ItemInstance item)
        {
            bool isEmpty = item == null || item.IsEmpty;

            if (_emptyOverlay != null)
                _emptyOverlay.SetActive(isEmpty);

            if (_icon != null)
            {
                _icon.enabled = !isEmpty;
                _icon.sprite  = isEmpty ? null : item.Definition.Icon;
            }

            if (_quantityText != null)
                _quantityText.text = (!isEmpty && item.Definition.MaxStackSize > 1)
                    ? item.Quantity.ToString()
                    : string.Empty;
        }
    }
}
