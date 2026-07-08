using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;


public class EnterPlace : MonoBehaviour
{
    private InputSystem_Actions _actions;
    
    [SerializeField] private String nextsceneName;
    [SerializeField] private String nextSpawnName;
    
    
    void Awake()
    {
        _actions = new InputSystem_Actions();
    }
    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.Player.Enable();
    
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.Player.Disable();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Qualcosa è entrato nel trigger: " + collision.gameObject.name);
        
        _actions.Player.Interact.performed += EnterLevel;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _actions.Player.Interact.performed -= EnterLevel;
    }

    private void EnterLevel(InputAction.CallbackContext obj)
    {
        Debug.Log("Tasto INTERACT premuto con successo!");
        // Disiscrivo l'evento per evitare doppie attivazioni o memory leak
        _actions.Player.Interact.performed -= EnterLevel;
        
        // Salva il nome dello spawn point nel GameController prima di cambiare scena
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
