using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    private int progressAmount;
    public Slider progressSlider;

    public GameObject player;
    public GameObject loadCanvas;
    public List<GameObject> levels;
    private int currentLevelIndex = 0;
    
    //GameOverScreen component
    public GameObject gameOverScreen;
    public TMP_Text survivedText;
    public Button restartButton;
    private int survivedLevelCount;

    public static event Action OnReset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        progressAmount = 0;
        Gem.onGemCollect += IncreaseProgressAmount;
        HoldToLoadLevel.onHoldComplete += LoadNextLevel;
        PlayerHealth.onPlayerDied += GameOverScreen;
        loadCanvas.SetActive(false);
        //GAME OVER INIT
        gameOverScreen.SetActive(false);
        restartButton.onClick.AddListener(ResetGame);
    }

    void IncreaseProgressAmount(int amount)
    {
        progressAmount += amount;
        progressSlider.value = progressAmount;
        if (progressAmount >= 100)
        {
            //levelcomplete
            loadCanvas.SetActive(true);
            Debug.Log("Level Complete");
        }
    }

    void LoadLevel(int levelIndex, bool wantSurvivedIncrease)
    {
        loadCanvas.SetActive(false);
        
        levels[currentLevelIndex].gameObject.SetActive(false);
        levels[levelIndex].gameObject.SetActive(true);

        player.transform.position = new Vector3(0, 0, 0);
        
        currentLevelIndex = levelIndex;
        progressAmount = 0;
        progressSlider.value = 0;
        if(wantSurvivedIncrease) survivedLevelCount++;
    }
    void LoadNextLevel()
    {
        //check che fa in modo che in caso il livello successivo sia fuori dall'array resetti il valore al livello 1 (0)
        int nextLevelIndex = (currentLevelIndex == levels.Count - 1) ? 0 : currentLevelIndex + 1;
        LoadLevel(nextLevelIndex, true);
    }

    void GameOverScreen()
    {
        gameOverScreen.SetActive(true);
        survivedText.text = "Survived" +  survivedLevelCount + " LEVEL";
        if (survivedLevelCount != 1) survivedText.text += "S";
        //pause game when Game Over is on
        Time.timeScale = 0;
        
    }

    public void ResetGame()
    {
        gameOverScreen.SetActive(false);
        survivedLevelCount = 0;
        LoadLevel(0, false);
        OnReset?.Invoke();
        //unpause game when Game Over is on
        Time.timeScale = 1;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
