using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameController : MonoBehaviour
{
    public static GameController Instance;
    
    [Header("LEVEL MANAGER")]
    [SerializeField] public String levelName = "Level1"; //testare, il valore viene cambiato dall'enter place potrebbe causare errori
    public string nextPlayerSpawnName;
    
    //INPUT for UI ELEMENT
    private InputSystem_Actions _actions;

    void Awake()
    {
        //Persistenza / Singleton
        if (Instance == null)
        {
            Instance = this; DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
        _actions = new InputSystem_Actions();
    }
    void OnEnable()
    {
        //attivare InputSystem 
        _actions.UI.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        _actions.UI.OpenOption.performed += OpenOption;
        
        PlayerHealth.onPlayerDied += GameOverScreen;
    }

    void OnDisable()
    {
        //disattivare InputSystem 
        _actions.UI.Disable();
        //Quando l' [Nome] viene performata un metodo viene dissociato
        _actions.UI.OpenOption.performed -= OpenOption;
        
        PlayerHealth.onPlayerDied -= GameOverScreen;
    }
    
    //metodi per UI Opzioni
    private void OpenOption(InputAction.CallbackContext context)
    {
        if (UIController.Instance != null)
        {
            UIController.Instance.OpenSetting();
        }
        else
        {
            Debug.Log("UIController mancante");
        }
    }
    
    //Metodi gestione Game over
    void GameOverScreen()
    {
        if (UIController.Instance != null)
        {
            UIController.Instance.GameOverScreen();
        }
        else
        {
            Debug.Log("UIController mancante");
        }
    }
}
