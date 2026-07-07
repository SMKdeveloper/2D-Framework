using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ItemDataPickup : MonoBehaviour, IItem
{
    [Header("Dati dell'oggetto")]
    [Tooltip("Inserisci qui il tuo ScriptableObject ItemData")]
    public ItemData itemToGive; 
    
    
    private SpriteRenderer spriteRenderer;
    
    // metodo chiamato automaticamente in Unity quando cambi qualcosa nell'Inspector
    private void OnValidate()
    {
        // Recuperiamo il componente SpriteRenderer dell'oggetto
        spriteRenderer = GetComponent<SpriteRenderer>();
        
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
        if (itemToGive != null && itemToGive.icon != null)
        {
            spriteRenderer.sprite = itemToGive.icon;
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