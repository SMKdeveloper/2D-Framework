using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Questo manager gestisce le funzioni dello shop usando ScriptableObjects
public class ShopManager : MonoBehaviour
{
    [Header("Pulsanti Generali")]
    [SerializeField] private Button closeShop;
    
    [Header("Database Oggetti disponibili nel negozio")]
    [Tooltip("Inserire gli ScriptableObject degli oggetti che possono apparire nel negozio")]
    [SerializeField] private List<ItemData> allAvailableItems;
    
    [Header("Slot del Negozio")]
    [SerializeField] private Button[] itemButtons;
    [SerializeField] private TextMeshProUGUI[] itemTexts;
    
    [Header("Pannello Informazioni UI")]
    [SerializeField] private GameObject infoPanelContainer;
    [SerializeField] private Image infoIcon;
    [SerializeField] private TextMeshProUGUI infoName;
    [SerializeField] private TextMeshProUGUI infoDescription;
    [SerializeField] private TextMeshProUGUI infoPrice;
    [SerializeField] private Button buyButton; // Il pulsante "Acquista" nel pannello info
    [SerializeField] private Button closeInfoButton;
    
    // Variabili per tenere traccia dell'oggetto e del bottone cliccati
    private ItemData selectedItem;
    private Button selectedButton; // fondamentale per nasconderlo dopo l'acquisto
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Init PanelInfo
        CloseInfoPanel();
        // Generiamo il negozio casuale ad ogni entrata del giocatore
        PopulateRandomShop();
        
        // Listeners pulsanti
        buyButton.onClick.AddListener(ConfirmPurchase);
        closeShop.onClick.AddListener(CloseShop);
        
        
        if (closeInfoButton != null)
        {
            closeInfoButton.onClick.AddListener(CloseInfoPanel);
        }
    }
    
    //metodo per la generazione randomica del negozio con filtro per oggetti già acquistati
    private void PopulateRandomShop()
    {
        // 1. Recuperiamo l'inventario attuale del giocatore per fare il confronto
        List<ItemData> playerInventory = new List<ItemData>();
        if (PlayerDataManager.Instance != null)
        {
            playerInventory = PlayerDataManager.Instance.GetInventory();
        }
        
        // lista temporanea di oggetti da pescare per evitare ripetizioni
        List<ItemData> pool = new List<ItemData>(allAvailableItems);
        //creazione della lista con filtro posseduti dal giocatore
        foreach (ItemData item in allAvailableItems)
        {
            // Se l'inventario NON contiene questo oggetto, lo aggiungiamo al pool estraibile.
            // (Se hai oggetti consumabili come pozioni che vuoi far ricomparire, potresti aggiungere
            // una condizione tipo: if (!playerInventory.Contains(item) || item.isConsumable) )
            if (!playerInventory.Contains(item))
            {
                pool.Add(item);
            }
        }
        // Ciclo per inserire gli oggetti nei pulsanti
        for (int i = 0; i < itemButtons.Length; i++)
        {
            if (pool.Count > 0)
            {
                // Peschiamo un oggetto casuale dalla lista
                int randomIndex = Random.Range(0, pool.Count);
                ItemData randomItem = pool[randomIndex];
                
                // Lo rimuoviamo dalla lista temporanea per non pescarlo due volte
                pool.RemoveAt(randomIndex); 

                // Aggiorniamo la grafica del bottone
                itemButtons[i].gameObject.SetActive(true);
                itemButtons[i].image.sprite = randomItem.icon;
                
                if (i < itemTexts.Length && itemTexts[i] != null)
                {
                    itemTexts[i].text = randomItem.itemName;
                }

                // IMPORTANTE: Salviamo variabili locali per la funzione Lambda
                ItemData capturedItem = randomItem;
                Button capturedButton = itemButtons[i];

                // Resettiamo vecchi listener e aggiungiamo il nuovo
                itemButtons[i].onClick.RemoveAllListeners();
                itemButtons[i].onClick.AddListener(() => SelectItem(capturedItem, capturedButton));
            }
            else
            {
                // Se non ci sono abbastanza oggetti per riempire i bottoni, spegniamo il bottone in più
                itemButtons[i].gameObject.SetActive(false);
            }
        }    
    }

    #region Metodi Info Panel
    // metodo che mostra i dati dell'oggetto quando il giocatore clicca sulla sua icona nello shop
    private void SelectItem(ItemData item, Button clickedButton)
    {
        if (item == null) return;

        selectedItem = item;
        selectedButton = clickedButton;
        
        // Accendiamo il pannello informazioni
        if (infoPanelContainer != null)
        {
            infoPanelContainer.SetActive(true);
        }
        
        // Aggiorniamo la UI grafica
        infoIcon.sprite = item.icon;
        infoIcon.enabled = true;
        infoName.text = item.itemName;
        infoDescription.text = item.description;
        infoPrice.text = "Costo: " + item.price;
        
        // Rendiamo cliccabile il pulsante di acquisto
        buyButton.interactable = true;
    }
    // Metodo che finalizza l'acquisto del giocatore quando preme "Acquista"
    private void ConfirmPurchase()
    {
        // Controllo di sicurezza
        if (selectedItem == null || PlayerDataManager.Instance == null) return;

        // Se il giocatore ha abbastanza soldi, l'acquisto va a buon fine
        if (PlayerDataManager.Instance.TrySpendMoney(selectedItem.price))
        {
            PlayerDataManager.Instance.AddItem(selectedItem);
            
            // Suono di successo (usa il tuo SoundEffectManager)
            SoundEffectManager.Play("PurchaseSuccess"); 
            Debug.Log($"Oggetto {selectedItem.itemName} acquistato con successo!");
            
            // Nascondiamo l'oggetto dal negozio e chiudiamo le info
            if (selectedButton != null)
            {
                selectedButton.gameObject.SetActive(false);
            }
            
            // Chiudiamo il pannello info in automatico dopo l'acquisto
            CloseInfoPanel();
        }
        else
        {
            // Suono di errore per fondi insufficienti
            SoundEffectManager.Play("ErrorClick"); 
            Debug.LogWarning("Soldi insufficienti!");
        }
    }
    
    //metodo per chiudere e resettare il pannello info
    private void CloseInfoPanel()
    {
        if (infoPanelContainer != null) 
        {
            infoPanelContainer.SetActive(false);
        }
        
        selectedItem = null;
        selectedButton = null;
        buyButton.interactable = false;
    }
    #endregion
    private void CloseShop()
    {
        Debug.Log("Uscire dal negozio!");

        // Salva il nome dello spawn point nel GameController prima di cambiare scena
        if (GameController.Instance != null)
        {
            GameController.Instance.nextPlayerSpawnName = "SpawnNegozio";
        }
        else
        {
            Debug.LogWarning("GameController.Instance non trovato nella scena!");
        }
        
        SoundEffectManager.Play("ButtonClick");
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Level)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}
