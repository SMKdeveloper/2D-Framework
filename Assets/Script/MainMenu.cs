using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    [SerializeField] Button startButton, musicSwitch, exitButton;
    
    [SerializeField] string levelToLoad;

    private void Start()
    {
        startButton.onClick.AddListener(StartGame);
        musicSwitch.onClick.AddListener(SwitchAudio);
        exitButton.onClick.AddListener(CloseGame);
    }

    private void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1); //aggiunere al prossimo livello
    }

    private void CloseGame()
    {
        Application.Quit();
        Debug.Log("Game is quitting"); // This will not be seen in the build
    }

    private void SwitchAudio()
    {
        
    }
}
