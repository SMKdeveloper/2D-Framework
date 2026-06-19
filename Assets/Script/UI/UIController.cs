using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//Controller dell'interfaccia grafica base del gioco
public class UIController : MonoBehaviour
{
    #region Singleton
 
    public static UIController Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    #endregion
    
    
    [SerializeField] private Slider musicSlider, sfxSlider;
    
    //OptionCanvas Component
    [SerializeField] public Canvas optionCanvas;
    [SerializeField] private Button exitButton, goToMenuButton, closeOption;
    
    //GameOverScreen component
    [SerializeField] private Canvas gameOverScreen;
    public Button restartButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //GAME OVER INIT 
        gameOverScreen.gameObject.SetActive(false);
        //Option canvas init
        optionCanvas.gameObject.SetActive(false);
        
        //Listeners
        restartButton.onClick.AddListener(ResetGame);
        closeOption.onClick.AddListener(CloseOption);
        goToMenuButton.onClick.AddListener(GoToMenu);
        //audioslider initiate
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
    public void ResetGame()
    {
        SoundEffectManager.Play("ButtonClick");
        
        string currentSceneName = SceneManager.GetActiveScene().name; 
        gameOverScreen.gameObject.SetActive(false);
        Time.timeScale = 1; //fai ripartire il tempo, altrimenti le routine non funziona
        //reset livello
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Unload(SceneDatabase.Slots.Session)
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession) 
            .Load(SceneDatabase.Slots.SessionContent, currentSceneName)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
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
    
    //chiuse opzioni / canvas 
    private void CloseOption()
    {
        optionCanvas.gameObject.SetActive(false);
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
}
