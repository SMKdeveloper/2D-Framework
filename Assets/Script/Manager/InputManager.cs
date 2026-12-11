using UnityEngine;
using UnityEngine.InputSystem;
using System;

//Questo manager gestisce gli INPUT del giocatore e i cambi da UI, GAME + cambio di input tra gamepad e mouse
[DefaultExecutionOrder(-100)] // Questo attributo dice a Unity di avviare questo script PRIMA di tutti gli altri!
public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get; private set; }
    // L'unica istanza dei comandi in tutto il gioco
    public InputSystem_Actions Actions { get; private set; }

    // Eventi pubblici a cui gli altri script si iscriveranno
    public event Action<Vector2> OnMovePerformed;
    public event Action OnMoveCanceled;
    public event Action OnJumpPerformed;
    public event Action OnJumpCanceled;
    public event Action OnDashPerformed;
    public event Action OnDropPlatPerformed;
    public event Action OnInteractPerformed;
    public event Action OnOpenOptionPerformed;
    public event Action OnInventoryPerformed;
    //Shooting Events
    public event Action OnShootPerformed;
    public event Action OnShootCanceled;
    public Vector2 AimInput { get; private set; } // Leggerà la levetta destra del Gamepad

    // Evento per la UI
    public event Action<string> OnControlSchemeChanged;
    public event Action OnUINavigatePerformed;
    public string CurrentControlScheme { get; private set; } = "Keyboard&Mouse";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Inizializzazione centralizzata
        Actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        Actions.Player.Enable();
        Actions.UI.Enable();
        // Eventi giocatore
        Actions.Player.Move.performed += HandleMove;
        Actions.Player.Move.canceled += HandleMoveCanceled;
        Actions.Player.Jump.performed += HandleJump;
        Actions.Player.Jump.canceled += HandleJumpCanceled;
        Actions.Player.Dash.performed += HandleDash;
        Actions.Player.DropPlat.performed += HandleDropPlat;
        Actions.Player.Interact.performed += HandleInteract;
        Actions.Player.Shoot.performed += HandleShoot;
        Actions.Player.Shoot.canceled += HandleShootCanceled;
        //Eventi UI
        Actions.UI.OpenOption.performed += HandleOpenOption;
        Actions.UI.Inventory.performed += HandleInventory;
        Actions.UI.Navigate.performed += HandleUINavigate;
        //testare
        Actions.Player.Look.performed += HandleAim;
        Actions.Player.Look.canceled += HandleAimCanceled;
    }

    private void OnDisable()
    {
        if (Actions != null)
        {
            
            Actions.UI.Navigate.performed -= HandleUINavigate;
            Actions.Player.Disable();
            Actions.UI.Disable();
        }
    }
    private void HandleUINavigate(InputAction.CallbackContext context)
    {
        CheckDevice(context); // Ora aggiorna CurrentControlScheme anche nei menu!
        OnUINavigatePerformed?.Invoke();
    }
    /// <summary>
    /// Attiva o disattiva lo stato di pausa del gioco, accendendo/spegnendo la mappa comandi del Player.
    /// </summary>
    public void SetPauseState(bool isPaused)
    {
        if (isPaused)
        {
            // FONDAMENTALE: Prima di spegnere la mappa, forziamo l'azzeramento del movimento.
            // Se il giocatore stava correndo, questo evita che continui a correre da solo dopo la pausa!
            OnMoveCanceled?.Invoke();
            
            Actions.Player.Disable(); // Il giocatore non può più fare nulla
            Time.timeScale = 0f;      // Il tempo di gioco si ferma
            Debug.Log("[INPUT MANAGER] Gioco in Pausa: Mappa Player Disattivata.");
        }
        else
        {
            Actions.Player.Enable();  // Il giocatore torna in gioco
            Time.timeScale = 1f;      // Il tempo riparte
            Debug.Log("[INPUT MANAGER] Gioco Ripreso: Mappa Player Attivata.");
        }
    }
    
    #region Handlers per l'Invocazione degli Eventi
    private void HandleMove(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnMovePerformed?.Invoke(context.ReadValue<Vector2>());
    }

    private void HandleMoveCanceled(InputAction.CallbackContext context)
    {
        OnMoveCanceled?.Invoke();
    }

    private void HandleJump(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnJumpPerformed?.Invoke();
    }

    private void HandleJumpCanceled(InputAction.CallbackContext context)
    {
        OnJumpCanceled?.Invoke();
    }

    private void HandleDash(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnDashPerformed?.Invoke();
    }

    private void HandleDropPlat(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnDropPlatPerformed?.Invoke();
    }

    private void HandleInteract(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnInteractPerformed?.Invoke();
    }

    // Rilevamento dinamico del tipo di controller in uso
    private void CheckDevice(InputAction.CallbackContext context)
    {
        if (context.control == null) return;

        string detectedScheme = (context.control.device is Gamepad) ? "Gamepad" : "Keyboard&Mouse";

        if (detectedScheme != CurrentControlScheme)
        {
            CurrentControlScheme = detectedScheme;
            OnControlSchemeChanged?.Invoke(CurrentControlScheme);
            Debug.Log($"[INPUT MANAGER] Periferica passata a: {CurrentControlScheme}");
        }
    }
    private void HandleOpenOption(InputAction.CallbackContext context)
    {
        OnOpenOptionPerformed?.Invoke();
    }

    private void HandleInventory(InputAction.CallbackContext context)
    {
        OnInventoryPerformed?.Invoke();
    }
    private void HandleShoot(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        OnShootPerformed?.Invoke();
    }

    private void HandleShootCanceled(InputAction.CallbackContext context)
    {
        OnShootCanceled?.Invoke();
    }

    private void HandleAim(InputAction.CallbackContext context)
    {
        CheckDevice(context);
        AimInput = context.ReadValue<Vector2>();
    }

    private void HandleAimCanceled(InputAction.CallbackContext context)
    {
        AimInput = Vector2.zero;
    }
    #endregion
}
