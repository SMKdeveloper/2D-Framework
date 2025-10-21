using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    [SerializeField] Button startButton, Exit;
    
    [SerializeField] string levelToLoad;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
        Exit.onClick.AddListener(CloseGame);
    }

    private void StartGame()
    {
        SceneManager.LoadScene(levelToLoad);
    }

    private void CloseGame()
    {
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }
}
