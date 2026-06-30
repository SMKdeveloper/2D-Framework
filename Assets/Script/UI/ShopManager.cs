using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Questo manager gestisce le funzioni dello shop usando ScriptableObjects
public class ShopManager : MonoBehaviour
{
    [Header("Pulsanti Generali")]
    [SerializeField] private Button closeShop;
    [SerializeField] private Button item1Button, item2Button, item3Button;
    [Header("Testo Pulsanti")]
    [SerializeField] private TextMeshProUGUI item1Text;
    [SerializeField] private TextMeshProUGUI item2Text;
    [SerializeField] private TextMeshProUGUI item3Text;
    
    [Header("Dati Oggetti")]
    [SerializeField] private ItemData item1Data;
    [SerializeField] private ItemData item2Data;
    [SerializeField] private ItemData item3Data;
    
    [Header("Pannello Informazioni UI")]
    [SerializeField] private Image infoIcon;
    [SerializeField] private TextMeshProUGUI infoName;
    [SerializeField] private TextMeshProUGUI infoDescription;
    [SerializeField] private TextMeshProUGUI infoPrice;
    [SerializeField] private Button buyButton; // Il pulsante "Acquista" nel pannello info
    
    // Variabile per tenere traccia dell'oggetto cliccato
    private ItemData selectedItem;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Nascondiamo l'icona e disabilitiamo il tasto acquista all'apertura dello shop
        infoIcon.enabled = false;
        buyButton.interactable = false;
        infoName.text = "Seleziona un oggetto";
        infoDescription.text = "";
        infoPrice.text = "";
        if (item2Data != null) item2Button.image.sprite = item2Data.icon;
        if (item3Data != null) item3Button.image.sprite = item3Data.icon;
        if (item1Data != null) item1Text.text = item1Data.itemName;
        if (item2Data != null) item2Text.text = item2Data.itemName;
        if (item3Data != null) item3Text.text = item3Data.itemName;
        if (item1Data != null) item1Button.image.sprite = item1Data.icon;
        // Listeners: usiamo le funzioni Lambda () => per passare i dati specifici
        item1Button.onClick.AddListener(() => SelectItem(item1Data));
        item2Button.onClick.AddListener(() => SelectItem(item2Data));
        item3Button.onClick.AddListener(() => SelectItem(item3Data));
        
        buyButton.onClick.AddListener(ConfirmPurchase);
        closeShop.onClick.AddListener(CloseShop);
    }
    
// metodo che mostra i dati dell'oggetto quando il giocatore clicca sulla sua icona nello shop
    private void SelectItem(ItemData item)
    {
        if (item == null) return;

        selectedItem = item;
        
        // Aggiorniamo la UI grafica
        infoIcon.sprite = item.icon;
        infoIcon.enabled = true;
        infoName.text = item.itemName;
        infoDescription.text = item.description;
        infoPrice.text = "Costo: " + item.price;
        
        // Rendiamo cliccabile il pulsante di acquisto
        buyButton.interactable = true;
    }
    // 2. Finalizza l'acquisto quando il giocatore preme "Acquista"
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
        }
        else
        {
            // Suono di errore per fondi insufficienti
            SoundEffectManager.Play("ErrorClick"); 
            Debug.LogWarning("Soldi insufficienti!");
        }
    }
    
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
