using UnityEngine;
using TMPro;

public class UIInputPromptUpdater : MonoBehaviour
{
    [Header("Riferimenti")]
    [Tooltip("Trascina qui il componente TextMeshPro della tua UI")]
    public TextMeshProUGUI promptText; 

    [Header("Testi da mostrare")]
    [SerializeField] private string keyboardText = "Premi [E] per entrare";
    [SerializeField] private string gamepadText = "Premi [X] per entrare";

    private bool isPlayerNearby = false;
    
    private void Awake()
    {
        // Nascondiamo il testo all'avvio del gioco
        SetPromptVisible(false);
    }
    
    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            // Ascolta il cambio schema dell'InputManager
            InputManager.Instance.OnControlSchemeChanged += UpdateUIText;
            
            // Imposta lo stato iniziale basandosi su quello memorizzato nel manager
            UpdateUIText(InputManager.Instance.CurrentControlScheme);
        }
        else
        {
            Debug.LogWarning("UIInputPromptUpdater: [InputManager] non trovato nel gioco!");
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnControlSchemeChanged -= UpdateUIText;
        }
    }

    private void UpdateUIText(string controlScheme)
    {
        if (controlScheme == "Gamepad")
        {
            promptText.text = gamepadText;
            Debug.Log("UI Aggiornata: Gamepad");
        }
        else 
        {
            promptText.text = keyboardText;
            Debug.Log("UI Aggiornata: Tastiera");
        }
    }
    
    #region Gestione Prossimità (Trigger)
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Se l'oggetto che entra nel collider è il Player
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            SetPromptVisible(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Se il Player esce dal collider, nascondiamo il testo
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            SetPromptVisible(false);
        }
    }

    private void SetPromptVisible(bool visible)
    {
        if (promptText != null)
        {
            promptText.gameObject.SetActive(visible);
        }
    }
    
    #endregion
    
}
