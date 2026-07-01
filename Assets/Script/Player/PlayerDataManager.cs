using System;
using System.Collections.Generic;
using UnityEngine;

//in questo script conteremo tutti i dati fondamentali del giocatore compreso l'inventario
public class PlayerDataManager : MonoBehaviour
{
    // Singleton Instance
    public static PlayerDataManager Instance { get; private set; }
    
    // Proprietà pubblica: permette di LEGGERE i soldi da fuori, ma modificabili solo da qui dentro
    public int Money => money;
    private int money;
    
    // INVENTARIO
    private List<ItemData> inventory = new List<ItemData>();

    // Evento per notificare la UI quando l'inventario cambia
    
    public static event Action onInventoryChange; // Notifica generica per monete e oggetti
    public static event Action<int> onMoneyChange;
    
    private void Awake()
    {
        // Gestione classica del Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); //forse non necessario essendo in DataScene
    }
    
    private void OnEnable()
    {
        Gem.onGemCollect += UpdateMoney;
    }

    private void OnDisable()
    {
        Gem.onGemCollect -= UpdateMoney;
    }
    
    private void UpdateMoney(int value)
    {
        money += value;
        Debug.Log("You have: " + money);
        onMoneyChange?.Invoke(money);
    }
    
    // Metodo per aggiungere oggetti all'inventario
    public void AddItem(ItemData item)
    {
        inventory.Add(item);
        Debug.Log($"Oggetto aggiunto all'inventario: {item}");
        // Questo log ci dirà se l'oggetto è davvero entrato in "cassaforte"
        Debug.Log($"[PlayerDataManager] Ho appena messo in inventario: {item.itemName}. Totale oggetti: {inventory.Count}");
        // Notifichiamo l'eventuale UI dell'inventario
        onInventoryChange?.Invoke();
    }
    
    //API
    // Metodo pubblico per detrarre i soldi dopo un acquisto
    public bool TrySpendMoney(int cost)
    {
        if (money >= cost)
        {
            money -= cost;
            onMoneyChange?.Invoke(money); // Notifica la UI del cambiamento
            Debug.Log($"Spesi {cost} monete. Rimanenti: {money}");
            return true; // Acquisto riuscito
        }
        
        Debug.LogWarning("Soldi insufficienti!");
        return false; // Acquisto fallito
    }
    
    //invia una lista degli oggetti nell'inventario
    public List<ItemData> GetInventory() => inventory;
    
    // metodo per controllare se si possiede un oggetto
    public bool HasItem(ItemData item)
    {
        return inventory.Contains(item);
    }
}
