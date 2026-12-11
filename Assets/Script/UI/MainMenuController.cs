using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
public class MainMenuController : MonoBehaviour
{
    [SerializeField] Button startButton, optionButton, exitButton, backButton, confirmButton, backMenuButton, languageSelector; //i due Backbutton fanno la stessa cosa cercare di unire il metodo
    [SerializeField] Canvas menuCanvasGroup, settingsCanvasGroup, tutorialCanvasGroup;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Toggle tutorialToggle;

    private void Start()
    {
        //Inizializza bottoni Main Menu
        startButton.onClick.AddListener(WantTutorial);
        optionButton.onClick.AddListener(OpenSetting);
        exitButton.onClick.AddListener(CloseGame);
        //Inizializza bottoni backToMenu
        backButton.onClick.AddListener(ReturnToMainMenu);
        backMenuButton.onClick.AddListener(ReturnToMainMenu);
        
        languageSelector.onClick.AddListener(ChangeLanguage);
       
        //inizializza bottoni Tutorial
        confirmButton.onClick.AddListener(StartGame);
        
        //setting the canvas
        menuCanvasGroup.gameObject.SetActive(true);
        settingsCanvasGroup.gameObject.SetActive(false);
        tutorialCanvasGroup.gameObject.SetActive(false);
    }


    //apre selezione tutorial
    private void WantTutorial()
    {
        SoundEffectManager.Play("ButtonClick"); 
        //Implementare TUTORIAL CHECK
        tutorialCanvasGroup.gameObject.SetActive(true);
        
        menuCanvasGroup.gameObject.SetActive(false); // Disattiva il menu principale per pulizia
    }
    
    // Metodo UNIFICATO per tornare al menu principale da qualsiasi sotto-schermata
    private void ReturnToMainMenu()
    {
        SoundEffectManager.Play("ButtonClick");
        
        // Spegne tutte le schermate secondarie
        settingsCanvasGroup.gameObject.SetActive(false);
        tutorialCanvasGroup.gameObject.SetActive(false);
        
        // Riattiva il menu principale
        menuCanvasGroup.gameObject.SetActive(true);
    }

    
    private void StartGame()
    {
        SoundEffectManager.Play("ButtonClick");
        if (tutorialToggle.isOn)
        {
            // Inizia il Tutorial
            SceneController.Instance
                .NewTransition()
                .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
                .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Tutorial) 
                .Unload(SceneDatabase.Slots.Menu)
                .WithClearUnusedAssets()
                .WithOverlay()
                .Perform();
        }
        else
        {
            // Salta il tutorial e va al Livello vero e proprio
            SceneController.Instance
                .NewTransition()
                .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
                .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Level) 
                .Unload(SceneDatabase.Slots.Menu)
                .WithClearUnusedAssets()
                .WithOverlay()
                .Perform();
        }
    }


    //Metodi Canvas Opzioni
    private void OpenSetting()
    {
        SoundEffectManager.Play("ButtonClick");
        settingsCanvasGroup.gameObject.SetActive(true);
        menuCanvasGroup.gameObject.SetActive(false);
        
        //funzionamento slider per selezione del volume background
        if (MusicManager.Instance != null)
        {
            musicSlider.value = MusicManager.Instance.backgroundVolume;
            
            musicSlider.onValueChanged.RemoveAllListeners(); // Evita di aggiungere listener duplicati ogni volta che apri le opzioni
            musicSlider.onValueChanged.AddListener(MusicManager.Instance.SetVolume);
        }
        
    }
    private void ChangeLanguage()
    {
        SoundEffectManager.Play("ButtonClick");

        // Assicurati che la localizzazione sia pronta
        if (!LocalizationSettings.InitializationOperation.IsDone) return;

        // Recupera il codice della lingua attuale (es. "en" o "it")
        string currentLocaleCode = LocalizationSettings.SelectedLocale.Identifier.Code;

        // Esegue il toggle tra Inglese e Italiano
        if (currentLocaleCode.StartsWith("en"))
        {
            SetLocaleCode("it");
        }
        else
        {
            SetLocaleCode("en");
        }
    }
    
    // Cerca e imposta il Locale corrispondente
    private void SetLocaleCode(string localeCode)
    {
        var availableLocales = LocalizationSettings.AvailableLocales.Locales;
        foreach (var locale in availableLocales)
        {
            if (locale.Identifier.Code.StartsWith(localeCode))
            {
                LocalizationSettings.SelectedLocale = locale;
                break;
            }
        }
    }
    private void CloseGame()
    {
        SoundEffectManager.Play("ButtonClick");
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }
    
}
