using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class MainMenuController : MonoBehaviour
{
    [System.Serializable]
    public class MenuScreen
    {
        public GameObject screenRoot;
        public Selectable firstSelected; // Accetta Button, Slider, Toggle, Dropdown...
    }
    
    [Header("Screens")]
    [SerializeField] private MenuScreen mainMenuScreen;
    [SerializeField] private MenuScreen settingsScreen;
    [SerializeField] private MenuScreen tutorialScreen;
    
    [Header("Buttons")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button frameworkButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private Button confirmTutorialButton;
    [SerializeField] private Button[] backButtons; // Unifica tutti i tasti "Indietro"
    
    [Header("Game Start Options")]
    [SerializeField] private Toggle tutorialToggle;
    
    private MenuScreen _currentScreen;

    private void Start()
    {
        //Inizializza bottoni Main Menu
        startButton.onClick.AddListener(() => ShowScreen(tutorialScreen));
        frameworkButton.onClick.AddListener(StartFrameworkMode);
        optionsButton.onClick.AddListener(() => ShowScreen(settingsScreen));
        exitButton.onClick.AddListener(CloseGame);
        confirmTutorialButton.onClick.AddListener(StartGame);
        //Inizializza dei bottoni backToMenu
        foreach (Button btn in backButtons)
        {
            if (btn != null)
                btn.onClick.AddListener(() => ShowScreen(mainMenuScreen));
        }
       
        // Stato iniziale senza suono di click
        SetActiveScreen(mainMenuScreen);
    }
    private void OnEnable()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnUINavigatePerformed += RestoreFocusIfLost;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.OnUINavigatePerformed -= RestoreFocusIfLost;
    }

    private void RestoreFocusIfLost()
    {
        // Se l'utente aveva cliccato a vuoto col mouse (focus perso) e ora usa il gamepad/tastiera:
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
        {
            if (_currentScreen != null && _currentScreen.firstSelected != null)
            {
                _currentScreen.firstSelected.Select();
            }
        }
    }
    
    private void ShowScreen(MenuScreen targetScreen)
    {
        SoundEffectManager.Play("ButtonClick");
        SetActiveScreen(targetScreen);
    }

    private void SetActiveScreen(MenuScreen targetScreen)
    {
        _currentScreen = targetScreen;

        mainMenuScreen.screenRoot.SetActive(targetScreen == mainMenuScreen);
        settingsScreen.screenRoot.SetActive(targetScreen == settingsScreen);
        tutorialScreen.screenRoot.SetActive(targetScreen == tutorialScreen);
        
        // Imposta il focus sul primo elemento della nuova schermata
        StartCoroutine(SelectElementNextFrame(targetScreen.firstSelected));
    }
    
    private IEnumerator SelectElementNextFrame(Selectable element)
    {
        // 1. Azzera la selezione attuale (obbligatorio in Unity per forzare il refresh visivo)
        EventSystem.current.SetSelectedGameObject(null);

        // 2. Aspetta la fine del frame affinché il GameObject sia completamente attivo
        yield return null;

        if (element != null && element.gameObject.activeInHierarchy)
        {
            element.Select();
        }
    }
    private void StartGame()
    {
        SoundEffectManager.Play("ButtonClick");
        // Elimina la duplicazione scegliendo solo la scena di destinazione
        var targetScene = tutorialToggle.isOn 
            ? SceneDatabase.Scenes.Tutorial 
            : SceneDatabase.Scenes.Level;

        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataSession)
            .Load(SceneDatabase.Slots.SessionContent, targetScene)
            .Unload(SceneDatabase.Slots.Menu)
            .WithClearUnusedAssets()
            .WithOverlay()
            .Perform();
    }
    private void StartFrameworkMode()
    {
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.DataFrame1)
            .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Game1)
            .Unload(SceneDatabase.Slots.Menu)
            .WithClearUnusedAssets()
            .WithOverlay()
            .Perform();
    }
    private void CloseGame()
    {
        SoundEffectManager.Play("ButtonClick");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Chiude il Play Mode anche nell'Editor
        #endif
    }
    
}
