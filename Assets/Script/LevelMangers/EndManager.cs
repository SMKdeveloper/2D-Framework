using UnityEngine;
using UnityEngine.UI;

public class EndManager : MonoBehaviour
{
    [SerializeField] private Button exitButton, goToMenuButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        exitButton.onClick.AddListener(CloseGame);
        goToMenuButton.onClick.AddListener(GoToMenu);
    }

    private void GoToMenu()
    {
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Unload(SceneDatabase.Slots.Session)
            .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }

    private void CloseGame()
    {
        SoundEffectManager.Play("ButtonClick");
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }
    
}
