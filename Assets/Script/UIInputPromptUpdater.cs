using UnityEngine;
using TMPro;

public class UIInputPromptUpdater : MonoBehaviour
{
    [Header("Riferimenti")]
    [Tooltip("Trascina qui il componente TextMeshPro della tua UI")]
    public TextMeshProUGUI promptText; 

    [Header("Testi da mostrare")]
    public string keyboardText = "Premi [E] per raccogliere";
    public string gamepadText = "Premi [X] per raccogliere";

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
}
