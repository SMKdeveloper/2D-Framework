using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public static GameController Instance;
    
    [Header("LEVEL MANAGER")]
    [SerializeField] public String nextLevel;

    public string nextPlayerSpawnName;
    
    //old code
    private int progressAmount;
    public Slider progressSlider; //delete
    
    //INPUT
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
  
        //HoldToLoadLevel.onHoldComplete += NextLevel;

        Gem.onGemCollect += IncreaseProgressAmount;
        PlayerHealth.onPlayerDied += GameOverScreen;
    }

    void OnDisable()
    {
        //disattivare InputSystem 
        _actions.UI.Disable();
        //Quando l' [Nome] viene performata un metodo viene dissociato
        _actions.UI.OpenOption.performed -= OpenOption;
        

        //HoldToLoadLevel.onHoldComplete -= NextLevel;
        Gem.onGemCollect -= IncreaseProgressAmount;
        PlayerHealth.onPlayerDied -= GameOverScreen;
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        progressAmount = 0;
    }

    
    void IncreaseProgressAmount(int amount)
    {
        progressAmount += amount;
        progressSlider.value = progressAmount;
        if (progressAmount >= 100)
        {
            //levelcomplete
            Debug.Log("Level Complete");
        }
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
