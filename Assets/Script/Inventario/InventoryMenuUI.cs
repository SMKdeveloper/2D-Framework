using UnityEngine;

public class InventoryMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject slotPrefab; // Il prefab creato sopra
    [SerializeField] private Transform inventoryPanelContainer;    // Il transform con il Grid Layout Group

    private void OnEnable()
    {
        // Ci iscriviamo all'evento per aggiornare la UI quando prendiamo nuovi oggetti
        PlayerDataManager.Instance.onInventoryChange += RefreshUI;
        RefreshUI(); //permette l'aggiornamento della UI quando il pannello è disattivato
    }

    private void OnDisable()
    {
        PlayerDataManager.Instance.onInventoryChange -= RefreshUI;
    }

    public void RefreshUI()
    {
        //Pulisce i vecchi slot
        foreach (Transform child in inventoryPanelContainer)
        {
            Destroy(child.gameObject);
        }

        //Crea un nuovo slot per ogni oggetto nel PlayerDataManager
        foreach (ItemData item in PlayerDataManager.Instance.GetInventory())
        {
            Debug.Log($"[InventoryMenuUI] Genero slot per: {item.itemName}"); //debug
            GameObject newSlot = Instantiate(slotPrefab, inventoryPanelContainer, false);
            newSlot.GetComponent<InventorySlotUI>().SetItem(item);
        }
    }
}