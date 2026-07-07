using UnityEngine;
using UnityEngine.InputSystem;

//Classe che gestisce la porta finale e i finali del gioco
public class FinalDoor : MonoBehaviour
{
    private InputSystem_Actions _actions;
    [SerializeField] private BoxCollider2D checkCollider;

    [SerializeField] private ItemData[] itemForFinalDoor;
    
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Qualcosa è entrato nel trigger: " + collision.gameObject.name);
        _actions.Player.Interact.performed += CheckItem;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _actions.Player.Interact.performed -= CheckItem;
    }
    private void CheckItem(InputAction.CallbackContext obj)
    {
        Debug.Log("Entrato nella zona della porta finale");
        //se il giocatore ha tutte e tre le chiavi, il gioco è completo
        if (PlayerDataManager.Instance.HasItem(itemForFinalDoor[0]) && PlayerDataManager.Instance.HasItem(itemForFinalDoor[1]) && PlayerDataManager.Instance.HasItem(itemForFinalDoor[2]))
        {
            //cambio scena al momento ritorno a menù
            SceneController.Instance
                .NewTransition()
                .Unload(SceneDatabase.Slots.SessionContent)
                .Unload(SceneDatabase.Slots.Session)
                .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.MainMenu)
                .WithOverlay()
                .WithClearUnusedAssets()
                .Perform();
        }
        else Debug.Log("Mancano gli oggetti necessari per passare!");
    }
}
