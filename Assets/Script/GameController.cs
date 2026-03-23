using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    private int progressAmount;
    public Slider progressSlider;
    
    //Lasciarli in UI o creare menu?
    [SerializeField] private Slider musicSlider, sfxSlider;

    //reafactor?
    public GameObject player;
    public GameObject loadCanvas;
 
    private InputSystem_Actions _actions;
    //OptionCanvas Component
    [SerializeField] private Canvas OptionCanvas;
    [SerializeField] private Button exitButton, goToMenuButton, closeOption;
    
    //GameOverScreen component // make a gameover manager?
    [SerializeField] private Canvas gameOverScreen;
    public Button restartButton;

    public static event Action OnReset;

    void Awake()
    {
        _actions = new InputSystem_Actions();
    }
    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.UI.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        _actions.UI.OpenOption.performed += OpenOption;
        
        Gem.onGemCollect += IncreaseProgressAmount;
        PlayerHealth.onPlayerDied += GameOverScreen;
    }


    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.UI.Disable();
        //Quando l' [Nome] viene performata un metodo viene dissociato
        _actions.UI.OpenOption.performed -= OpenOption;
        
        Gem.onGemCollect -= IncreaseProgressAmount;
        PlayerHealth.onPlayerDied -= GameOverScreen;
    }
    
    void OnDestroy() 
    {
        Gem.onGemCollect -= IncreaseProgressAmount;
        PlayerHealth.onPlayerDied -= GameOverScreen;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        progressAmount = 0;
        loadCanvas.SetActive(false);
        //GAME OVER INIT 
        gameOverScreen.gameObject.SetActive(false);
        //Option canvas init
        OptionCanvas.gameObject.SetActive(false);
        
        //Listeners
        restartButton.onClick.AddListener(ResetGame);
        closeOption.onClick.AddListener(CloseOption);
        goToMenuButton.onClick.AddListener(GoToMenu);
        //audioslider initiate
        musicSlider.onValueChanged.AddListener(delegate { MusicManager.SetVolume(musicSlider.value); });
        sfxSlider.onValueChanged.AddListener(delegate {SoundEffectManager.SetVolume(sfxSlider.value); });
    }

    void IncreaseProgressAmount(int amount)
    {
        progressAmount += amount;
        progressSlider.value = progressAmount;
        if (progressAmount >= 100)
        {
            //levelcomplete
            loadCanvas.SetActive(true);
            Debug.Log("Level Complete");
        }
    }
    
    //metodi per UI Opzioni
    private void OpenOption(InputAction.CallbackContext context)
    {
        OptionCanvas.gameObject.SetActive(true);
    }

    //chiuse opzioni / canvas 
    private void CloseOption()
    {
        OptionCanvas.gameObject.SetActive(false);
    }

    private void GoToMenu()
    {
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
            .Unload(SceneDatabase.Slots.Session)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
    
    //Metodi gestione Game over
    void GameOverScreen()
    {
        if (gameOverScreen != null) 
        {
            gameOverScreen.gameObject.SetActive(true);
            //pause game when Game Over is on
            Time.timeScale = 0;
        }
        else 
        {
            Debug.LogError("Il riferimento a GameOverScreen è nullo!");
        }
    }

    private void ResetGame()
    {
        //string currentSceneName = SceneManager.GetActiveScene().name; 
        gameOverScreen.gameObject.SetActive(false);
        //reset livello
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.Tutorial)
            .WithOverlay()
            .Perform();
        //OnReset?.Invoke();
        //unpause game when Game Over is on
        Time.timeScale = 1;
    }
}
