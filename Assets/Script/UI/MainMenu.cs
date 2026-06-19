using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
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
        //Inizializza bottoni Setting
        backButton.onClick.AddListener(CloseSetting);
        //languageSelector.onClick.AddListener(ChangeLanguage);
        //inizializza bottoni Tutorial
        confirmButton.onClick.AddListener(StartGame);
        backMenuButton.onClick.AddListener(CloseTutorial);
        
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
    }
    private void CloseTutorial()
    {
        SoundEffectManager.Play("ButtonClick");
        tutorialCanvasGroup.gameObject.SetActive(false);
        menuCanvasGroup.gameObject.SetActive(true);
    }
    
    private void StartGame()
    {
        SoundEffectManager.Play("ButtonClick");
        if (tutorialToggle.isOn)
        {
            //Inizia Livello tutorial
            SceneController.Instance
                .NewTransition()
                .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
                .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Level)
                
                .Unload(SceneDatabase.Slots.Menu)
                .WithClearUnusedAssets()
                .WithOverlay()
                .Perform();
        }
        else
        {
            //Inizia Livello senza tutorial
            SceneController.Instance
                .NewTransition()
                .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
                .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Tutorial)
                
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
        musicSlider.onValueChanged.AddListener(delegate { MusicManager.SetVolume(musicSlider.value); });
        
    }

    private void CloseSetting()
    {
        SoundEffectManager.Play("ButtonClick");
        settingsCanvasGroup.gameObject.SetActive(false);
        menuCanvasGroup.gameObject.SetActive(true);
    }
    private void ChangeLanguage()
    {
        //logica per il cambio di lingua in runtime
    }
    private void CloseGame()
    {
        SoundEffectManager.Play("ButtonClick");
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }
    
}
