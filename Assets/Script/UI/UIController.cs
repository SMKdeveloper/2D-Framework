using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

//Controller dell'interfaccia grafica base del gioco
public class UIController : MonoBehaviour
{
    public static UIController Instance;
    
    [Header("SOUND UI COMPONENTS")]
    [SerializeField] private Slider musicSlider, sfxSlider;
    
    [Header("OPTION CANVAS COMPONENTS")]
    [SerializeField] private Canvas optionCanvas;
    [SerializeField] private Button exitButton, goToMenuButton, closeOption;
    
    [Header("GAME OVER SCREEN COMPONENTS")]
    [SerializeField] private Canvas gameOverScreen;
    [SerializeField] private Button restartButton;

    [Header("MONEY AND INVENTORY COMPONENTS")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private Canvas inventoryCanvas;
    
    void Awake()
    {
        //singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    
    private void OnEnable()
    {
        // Iscrizione agli eventi globali della UI
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnOpenOptionPerformed += HandleOpenOptionInput;
            InputManager.Instance.OnInventoryPerformed += OpenInventory;
        }
        
        // Iscrizione con controllo di sicurezza per evitare errori di caricamento multi-scena
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.onMoneyChange += UpdateMoneyUI;
        }
    }
    
    private void OnDisable()
    {
        // Disiscrizione
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnOpenOptionPerformed -= HandleOpenOptionInput;
            InputManager.Instance.OnInventoryPerformed -= OpenInventory;
        }
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.onMoneyChange -= UpdateMoneyUI;
        }
    }
    
    //TESTARE SE TENERE, POTREBBE ESSERE IL FIX PER I SINGLETON
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // INIZIALIZZAZIONE CANVAS
        gameOverScreen.gameObject.SetActive(false);
        optionCanvas.gameObject.SetActive(false);
        if (inventoryCanvas != null) inventoryCanvas.gameObject.SetActive(false);
        else Debug.LogError("Il riferimento a InventoryScreen è nullo!");
        //money UI INIT
        if (PlayerDataManager.Instance != null)
        {
            // Trucco di sicurezza: ci disiscriviamo e reiscriviamo per essere certi al 100% 
            // che l'evento sia collegato ora che tutti i manager sono svegli
            PlayerDataManager.Instance.onMoneyChange -= UpdateMoneyUI;
            PlayerDataManager.Instance.onMoneyChange += UpdateMoneyUI;

            // Mostriamo i soldi reali attualmente salvati nel manager
            UpdateMoneyUI(PlayerDataManager.Instance.Money);
        }
        else
        {
            if (moneyText != null) moneyText.text = "0 Money";
            Debug.LogWarning("[UI] PlayerDataManager non trovato in questa scena durante lo Start.");
        }
        
        //Listeners
        restartButton.onClick.AddListener(ResetGame);
        closeOption.onClick.AddListener(CloseSetting);
        goToMenuButton.onClick.AddListener(GoToMenu);
        
        // Sincronizziamo gli slider con i volumi attuali all'avvio
        if (MusicManager.Instance != null)
        {
            musicSlider.value = MusicManager.Instance.backgroundVolume;
            musicSlider.onValueChanged.AddListener(MusicManager.Instance.SetVolume);
        }

        if (SoundEffectManager.Instance != null)
        {
            sfxSlider.value = SoundEffectManager.Instance.sfxVolume;
            sfxSlider.onValueChanged.AddListener(SoundEffectManager.Instance.SetVolume);
        }
    }

    #region Gestione Input
    private void HandleOpenOptionInput()
    {
        // Se il game over è attivo, blocchiamo l'apertura delle opzioni
        if (gameOverScreen.gameObject.activeSelf) return;

        // Toggle: se è chiuso lo apre, se è aperto lo chiude
        if (optionCanvas.gameObject.activeSelf) CloseSetting();
        else OpenSetting();
    }
    
    private void OpenInventory()
    {
        // Non aprire l'inventario se c'è il game over o siamo nelle opzioni
        if (gameOverScreen.gameObject.activeSelf || optionCanvas.gameObject.activeSelf) return;

        if (inventoryCanvas != null)
        {
            bool isCurrentlyOpen = inventoryCanvas.gameObject.activeSelf;
            bool nextState = !isCurrentlyOpen;
            inventoryCanvas.gameObject.SetActive(!isCurrentlyOpen);
            SoundEffectManager.Play("ButtonClick");
            // Chiediamo all'InputManager di gestire la pausa/ripresa del gioco
            InputManager.Instance.SetPauseState(nextState);
        }
    }
    #endregion
    
    private void OpenSetting()
    {
        optionCanvas.gameObject.SetActive(true);
        SoundEffectManager.Play("ButtonClick");
        InputManager.Instance.SetPauseState(true);
    }
    
    //chiuse opzioni / canvas 
    private void CloseSetting()
    {
        optionCanvas.gameObject.SetActive(false);
        // Ritorniamo in gioco SOLO se anche l'inventario è chiuso
        if (inventoryCanvas != null && !inventoryCanvas.gameObject.activeSelf)
        {
            InputManager.Instance.SetPauseState(false);
        }
    }
    
    /* da testare
     * reset totale dei dati del giocatore NO SAVE DATA
     */

    private void GoToMenu()
    {
        SoundEffectManager.Play("ButtonClick");
        // FONDAMENTALE: Ripristiniamo lo stato di gioco tramite l'InputManager.
        // Questo non solo rimette il Time.timeScale a 1, ma riaccende anche la mappa
        // dei comandi del Player, evitando che rimanga "bloccato" nella partita successiva.
        if (InputManager.Instance != null)
        {
            InputManager.Instance.SetPauseState(false);
        }
        else
        {
            Time.timeScale = 1; // Fallback di sicurezza se l'InputManager non esiste
        }
        
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Unload(SceneDatabase.Slots.Session)
            .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    
    public void GameOverScreen()
    {
        
        if (gameOverScreen != null) 
        {
            gameOverScreen.gameObject.SetActive(true);
            // Mette in pausa il gioco durante il Game Over
            Time.timeScale = 0;
        }
        else 
        {
            Debug.LogError("Il riferimento a GameOverScreen è nullo!");
        }
    }
    
    //da fixare reset spawn position
    private void ResetGame()
    {
        SoundEffectManager.Play("ButtonClick");
        gameOverScreen.gameObject.SetActive(false);
        
        // FONDAMENTALE: Ripristiniamo lo stato di gioco tramite l'InputManager.
        // Questo non solo rimette il Time.timeScale a 1, ma riaccende anche la mappa
        // dei comandi del Player, evitando che rimanga "bloccato" nella partita successiva.
        if (InputManager.Instance != null) InputManager.Instance.SetPauseState(false);
        else Time.timeScale = 1; // Fallback di sicurezza se l'InputManager non esiste
        // Deleghiamo l'operazione alla Coroutine per rispettare i tempi del SceneController - reset level
        StartCoroutine(ResetGameRoutine());
    }
    
    private IEnumerator ResetGameRoutine()
    {
        // 1. Facciamo partire la transizione asincrona e "catturiamo" la sua Coroutine
        Coroutine sceneTransition = SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Load(SceneDatabase.Slots.SessionContent, GameController.Instance.levelName)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();

        // Aspettiamo che il SceneController abbia finito fade in, load, unload e fade out
        if (sceneTransition != null)
        {
            yield return sceneTransition;
        }

        // ORA che il livello è ricaricato
        if (PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.ResetHealth();
        }
    }
    
    private void UpdateMoneyUI(int currentMoney)
    {
        if (moneyText != null)
        {
            moneyText.text = $"{currentMoney} Money";
        }
    }
}
