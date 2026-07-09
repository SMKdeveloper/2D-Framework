using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameController : MonoBehaviour
{
    public static GameController Instance;
    
    [Header("SPAWN LEVEL MANAGER")]
    [SerializeField] public String levelName = "Level1"; //testare, il valore viene cambiato dall'enter place potrebbe causare errori
    public string nextPlayerSpawnName = "Respawn";
    
    void Awake()
    {
        //Persistenza / Singleton
        if (Instance == null)
        {
            Instance = this; 
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void OnEnable()
    {
        PlayerHealth.onPlayerDied += GameOverScreen;
    }

    void OnDisable()
    {
        PlayerHealth.onPlayerDied -= GameOverScreen;
    }
    
    //Metodi gestione Game over
    void GameOverScreen()
    {
        if (UIController.Instance != null)
        {
            UIController.Instance.GameOverScreen();
        }
        else
        {
            Debug.Log("UIController mancante");
        }
    }
}
