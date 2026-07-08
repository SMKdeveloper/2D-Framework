using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInputBridge : MonoBehaviour
{
    // Evento statico globale accessibile da QUALSIASI scena
    public static event Action<string> OnControlSchemeChanged;
    
    // Proprietà per leggere lo schema attuale in qualunque momento
    public static string CurrentScheme { get; private set; } = "Keyboard&Mouse";

    private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        playerInput.onControlsChanged += HandleControlsChanged;
        // Salva lo schema iniziale (es. all'avvio del gioco)
        CurrentScheme = playerInput.currentControlScheme;
    }

    private void OnDisable()
    {
        playerInput.onControlsChanged -= HandleControlsChanged;
    }

    private void HandleControlsChanged(PlayerInput input)
    {
        CurrentScheme = input.currentControlScheme;
        
        Debug.Log($"[BRIDGE] L'Input System ha appena cambiato lo schema in: '{CurrentScheme}'");
        
        // Notifica a tutta la UI del gioco (ovunque sia) che il controller è cambiato
        OnControlSchemeChanged?.Invoke(CurrentScheme);
    }
    private void Start()
    {
        if (Gamepad.current != null)
        {
            Debug.Log($"[INPUT] Gamepad rilevato con successo: {Gamepad.current.displayName}");
        }
        else
        {
            Debug.LogWarning("[INPUT] Nessun Gamepad rilevato dal computer! Controlla il cavo/bluetooth.");
        }
    }
}
