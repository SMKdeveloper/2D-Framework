using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    public void SetItem(ItemData item)
    {
        iconImage.sprite = item.icon;
        iconImage.enabled = true;
    }
}
