using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class EnterPlace : MonoBehaviour
{
    [SerializeField] private String nextsceneName;
    [SerializeField] private String nextSpawnName;

    private bool _isPlayerInside = false;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && InputManager.Instance != null)
        {
            // RISOLUZIONE BUG MULTI-COLLIDER PLAYER: 
            // Se il player risulta già registrato come "dentro", ignoriamo i collider successivi
            if (_isPlayerInside) return;
            
            _isPlayerInside = true;
            InputManager.Instance.OnInteractPerformed += EnterLevel;
            Debug.Log("Giocatore nel Trigger. Tasto INTERACT pronto.");
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CleanUpInteraction();
        }
    }
    
    private void OnDisable()
    {
        // Sicurezza fondamentale per evitare crash o leak durante il cambio scena
        CleanUpInteraction();
    }
    
    private void CleanUpInteraction()
    {
        if (_isPlayerInside && InputManager.Instance != null)
        {
            InputManager.Instance.OnInteractPerformed -= EnterLevel;
        }
        _isPlayerInside = false;
    }

    private void EnterLevel()
    {
        Debug.Log("Tasto INTERACT premuto con successo!");
        // Rimuoviamo subito l'ascolto per evitare pressioni multiple accidentali
        CleanUpInteraction();
        
        // Salva i dati di spawn nel GameController
        if (GameController.Instance != null)
        {
            GameController.Instance.nextPlayerSpawnName = nextSpawnName;
            GameController.Instance.levelName = nextsceneName;
        }
        else
        {
            Debug.LogWarning("[GameController] non trovato nella scena!");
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
