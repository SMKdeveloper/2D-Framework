using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemDataPickup : MonoBehaviour, IItem
{
    [Header("Dati dell'oggetto")]
    [Tooltip("Inserisci qui il tuo ScriptableObject ItemData")]
    public ItemData itemToGive; 
    
    [Header("Sostituzione se già posseduto")]
    [Tooltip("Prefab da generare al posto di questo oggetto se è già presente nell'inventario del giocatore")]
    [SerializeField] private GameObject replacementPrefab;
    
    private SpriteRenderer spriteRenderer;
    
    // metodo chiamato automaticamente in Unity quando cambi qualcosa nell'Inspector
    private void OnValidate()
    {
        UpdateSprite();
    }
    
    private void UpdateSprite()
    {
        if (spriteRenderer == null)
        {
            // Recuperiamo il componente SpriteRenderer dell'oggetto
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (itemToGive != null && itemToGive.icon != null)
        {
            // Cambia lo sprite dell'oggetto in quello dello ScriptableObject
            spriteRenderer.sprite = itemToGive.icon;
        }
    }
    
    // Viene eseguito all'avvio del gioco (per sicurezza, se crei l'oggetto via codice)
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }
    
    private void Start()
    {
        CheckIfAlreadyOwned();
    }
    
    private void CheckIfAlreadyOwned()
    {
        // controllo se il giocatore possiede già questo oggetto nell'inventario
        if (itemToGive != null && PlayerDataManager.Instance != null && PlayerDataManager.Instance.HasItem(itemToGive))
        {
            // Se abbiamo assegnato un prefab sostitutivo, lo generiamo nella stessa posizione
            if (replacementPrefab != null)
            {
                Instantiate(replacementPrefab, transform.position, transform.rotation, transform.parent);
            }

            // Distruggiamo questo oggetto unico per far spazio al sostituto
            Destroy(gameObject);
        }
    }
    
    public void Collect()
    {
        // Aggiungo l'oggetto all'inventario
        PlayerDataManager.Instance.AddItem(itemToGive);
        
        // Distruggo l'oggetto
        Destroy(gameObject);
    }
}