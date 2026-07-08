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
        // Ci iscriviamo all'evento globale del ponte
        PlayerInputBridge.OnControlSchemeChanged += UpdateUIText;
        
        // Impostiamo il testo iniziale basandoci sullo stato attuale del giocatore
        UpdateUIText(PlayerInputBridge.CurrentScheme);
    }

    private void OnDisable()
    {
        // Ci disiscriviamo per evitare errori di memoria
        PlayerInputBridge.OnControlSchemeChanged -= UpdateUIText;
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
