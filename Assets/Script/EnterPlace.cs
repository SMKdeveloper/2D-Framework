using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EnterPlace : MonoBehaviour
{
    private InputSystem_Actions _actions;
    
    [SerializeField] private String sceneName;
    
    public static event Action onEnterPlace;
    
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
        _actions.Player.Interact.performed += EnterLevel;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _actions.Player.Interact.performed -= EnterLevel;
    }

    private void EnterLevel(InputAction.CallbackContext obj)
    {
        onEnterPlace.Invoke();
        
    }
}
