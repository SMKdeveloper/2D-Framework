using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Controller dell'interfaccia grafica base del gioco
public class UIController : MonoBehaviour
{
    public static UIController Instance;
    
    //SoundComponent
    [SerializeField] private Slider musicSlider, sfxSlider;
    
    //OptionCanvas Component
    [SerializeField] public Canvas optionCanvas;
    [SerializeField] private Button exitButton, goToMenuButton, closeOption;
    
    //GameOverScreen component
    [SerializeField] private Canvas gameOverScreen;
    public Button restartButton;

    [SerializeField] private TMP_Text moneyText;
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
        PlayerDataManager.onMoneyChange += UpdateMoneyUI;
    }

    private void OnDisable()
    {
        PlayerDataManager.onMoneyChange -= UpdateMoneyUI;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //GAME OVER INIT 
        gameOverScreen.gameObject.SetActive(false);
        //Option canvas init
        optionCanvas.gameObject.SetActive(false);
        //money UI INITI
        if (moneyText != null)
        {
            moneyText.text = "0 Money";
        }
        //Listeners
        restartButton.onClick.AddListener(ResetGame);
        closeOption.onClick.AddListener(CloseOption);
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

    public void OpenSetting()
    {
        optionCanvas.gameObject.SetActive(true);
        SoundEffectManager.Play("ButtonClick");
    }
    
        
    //chiuse opzioni / canvas 
    private void CloseOption()
    {
        optionCanvas.gameObject.SetActive(false);
    }
    
    /* da testare
     * reset totale dei dati del giocatore NO SAVE DATA
     */

    private void GoToMenu()
    {
        SoundEffectManager.Play("ButtonClick");
        Time.timeScale = 1;
        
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
    public void ResetGame()
    {
        SoundEffectManager.Play("ButtonClick");
        gameOverScreen.gameObject.SetActive(false);
        Time.timeScale = 1; //fai ripartire il tempo, altrimenti le routine non funziona
        //reset livello
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Unload(SceneDatabase.Slots.Session)
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession) 
            .Load(SceneDatabase.Slots.SessionContent, GameController.Instance.levelName)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
    
    private void UpdateMoneyUI(int currentMoney)
    {
        if (moneyText != null)
        {
            moneyText.text = currentMoney + "Money"; 
        }
    }
}
