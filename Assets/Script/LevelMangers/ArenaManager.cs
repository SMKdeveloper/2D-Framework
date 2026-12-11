using System;
using UnityEngine;

// Questa classe gestisce il livello dell'arena
public class ArenaManager : MonoBehaviour
{
    private int maxArenaLevel;
    
    private String nextsceneName = "Level1";
    private String nextSpawnName = "SpawnArena";
    
    private int enemiesKilled;
    [SerializeField] private int maxEnemyToKill; // numero di nemici da sconfiggere per vincere l'Arena

    [SerializeField] ItemData arenaReward; // reward alla vincita dell'Arena
    
    void OnEnable()
    {
        Enemy.OnAnyEnemyDeath += UpdateProgress;
    }

    void OnDisable()
    {
        Enemy.OnAnyEnemyDeath -= UpdateProgress;
    }
    
    //metodo che controlla che si siano sconfitti abbastanza nemici per vincere
    private void UpdateProgress()
    {
        enemiesKilled++;
        if (enemiesKilled >= maxEnemyToKill)
        {
            Win();
        }
    }
    
    //metodo che gestisce le condizioni di vittoria dell'arena
    private void Win()
    {
        if (PlayerDataManager.Instance == null) return;
        else Debug.Log("missing player data");
        //aggiunge il reward item all'inventario del giocatore
        PlayerDataManager.Instance.AddItem(arenaReward);
        SoundEffectManager.Play("ArenaWin"); 
        Debug.Log($"Oggetto {arenaReward.itemName} vinto tramite l'arena!");
        
        // esce dall'arena e torna al livello principale
        if (GameController.Instance != null)
        {
            GameController.Instance.nextPlayerSpawnName = nextSpawnName;
            GameController.Instance.levelName = nextsceneName;
        }
        else
        {
            Debug.LogWarning("GameController.Instance non trovato nella scena!");
        }
        
        //cambio scena
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Load(SceneDatabase.Slots.SessionContent, nextsceneName)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}
