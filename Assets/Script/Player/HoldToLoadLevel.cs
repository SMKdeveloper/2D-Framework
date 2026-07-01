using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HoldToLoadLevel : MonoBehaviour
{
    public float holdDuration = 1f; //How long you have to hold down for

    public Image fillCircle;

    private float holtTimer = 0;
    private bool isHolding = false;
    
    private InputSystem_Actions _actions;
    
    public static event Action onHoldComplete;
    void Awake()
    {
        _actions = new InputSystem_Actions(); 
    }
    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.Player.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        //_actions.Player.Hold.started += OnHold;
       
        
        //check di quando l'azione smette di essere eseguita
        //_actions.Player.Hold.canceled += ResetHold;
        
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.Player.Disable();
        
        //Quando l' [Nome] viene performata un metodo viene dissociato
        //_actions.Player.Hold.started -= OnHold;
        //_actions.Player.Hold.canceled -= ResetHold;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (isHolding)
        {
            holtTimer += Time.deltaTime;
            fillCircle.fillAmount =  holtTimer / holdDuration;
            if (holtTimer >= holdDuration)
            {
                //hold complted
                //Load Next Level
                if (onHoldComplete != null) onHoldComplete.Invoke();
            }
        }
    }

    private void OnHold(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isHolding = true;
            Debug.Log("Hold started");
        }   
    }

    private void ResetHold(InputAction.CallbackContext context)
    {
        isHolding = false;
        holtTimer = 0;
        fillCircle.fillAmount = 0;
    }
}
