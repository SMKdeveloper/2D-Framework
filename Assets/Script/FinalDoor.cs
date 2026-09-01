using UnityEngine;
using UnityEngine.InputSystem;

//Classe che gestisce la porta finale e i finali del gioco
public class FinalDoor : MonoBehaviour
{

    [SerializeField] private BoxCollider2D checkCollider; //forse inutile
    [SerializeField] private ItemData[] itemForFinalDoor;
    
    private bool _isPlayerInside;
    private void OnDisable()
    {
        CleanUpInteraction();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && InputManager.Instance != null)
        {
            Debug.Log("Giocatore nella zona della porta finale: " + collision.gameObject.name);
            _isPlayerInside = true;
            InputManager.Instance.OnInteractPerformed += CheckItem;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CleanUpInteraction();
        }
    }
    private void CheckItem()
    {
        Debug.Log("Entrato nella logica della porta finale");
        // Disiscrizione temporanea per evitare pressioni multiple
        CleanUpInteraction();
        //se il giocatore ha tutte e tre le chiavi, il gioco è completo
        if (PlayerDataManager.Instance.HasItem(itemForFinalDoor[0]) || PlayerDataManager.Instance.HasItem(itemForFinalDoor[3]) && PlayerDataManager.Instance.HasItem(itemForFinalDoor[1]) && PlayerDataManager.Instance.HasItem(itemForFinalDoor[2]))
        {
            //cambio scena al momento ritorno a menù
            SceneController.Instance
                .NewTransition()
                .Unload(SceneDatabase.Slots.SessionContent)
                .Unload(SceneDatabase.Slots.Session)
                .Load(SceneDatabase.Slots.Menu, SceneDatabase.Scenes.EndGame)
                .WithOverlay()
                .WithClearUnusedAssets()
                .Perform();
        }
        else Debug.Log("Mancano gli oggetti necessari per passare!");
        _isPlayerInside = true;
        InputManager.Instance.OnInteractPerformed += CheckItem;
    }
    
    private void CleanUpInteraction()
    {
        if (_isPlayerInside && InputManager.Instance != null)
        {
            InputManager.Instance.OnInteractPerformed -= CheckItem;
        }
        _isPlayerInside = false;
    }
}
