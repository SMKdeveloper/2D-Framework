using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    [SerializeField] Button startButton, optionButton, exitButton, backButton;
    [SerializeField] Canvas menuCanvasGroup, settingsCanvasGroup;
    [SerializeField] string levelToLoad;

    private void Start()
    {
        
        startButton.onClick.AddListener(StartGame);
        optionButton.onClick.AddListener(OpenSetting);
        exitButton.onClick.AddListener(CloseGame);
        backButton.onClick.AddListener(CloseSetting);
        
        //setting the canvas
        menuCanvasGroup.gameObject.SetActive(true);
        settingsCanvasGroup.gameObject.SetActive(false);
    }

    private void StartGame()
    {
        SceneController.Instance
            .NewTransition()
            .Load(SceneDatabase.Slots.Session, SceneDatabase.Scenes.Level)
            .Unload(SceneDatabase.Slots.Menu)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    private void CloseGame()
    {
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }

    private void OpenSetting()
    {
        settingsCanvasGroup.gameObject.SetActive(true);
        menuCanvasGroup.gameObject.SetActive(false);
    }

    private void CloseSetting()
    {
        settingsCanvasGroup.gameObject.SetActive(false);
        menuCanvasGroup.gameObject.SetActive(true);
    }
}
