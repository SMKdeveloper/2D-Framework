using UnityEngine;
using UnityEngine.UI;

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
    
    //Lasciarli in UI o creare menu?
    [SerializeField] private Slider musicSlider, sfxSlider;
    //OptionCanvas Component
    [SerializeField] public Canvas OptionCanvas;
    [SerializeField] private Button exitButton, goToMenuButton, closeOption;
    
    //GameOverScreen component // make a gameover manager?
    [SerializeField] private Canvas gameOverScreen;
    public Button restartButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    public void OpenSetting()
    {
        OptionCanvas.gameObject.SetActive(true);
    }
    public void ResetGame()
    {
        //string currentSceneName = SceneManager.GetActiveScene().name; 
        gameOverScreen.gameObject.SetActive(false);
        Time.timeScale = 1; //fai ripartire il tempo, altrimenti le routine non funzionano
        //reset livello
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Tutorial)
            .WithOverlay()
            .Perform();
        //OnReset?.Invoke();
    }
    private void GoToMenu()
    {
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
            .Unload(SceneDatabase.Slots.SessionContent)
            .WithOverlay()
            .Perform();
    }
    
    //chiuse opzioni / canvas 
    private void CloseOption()
    {
        OptionCanvas.gameObject.SetActive(false);
    }
    
    public void GameOverScreen()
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
}
