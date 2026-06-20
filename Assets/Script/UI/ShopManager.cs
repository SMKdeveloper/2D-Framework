using UnityEngine;
using UnityEngine.UI;

//Questo manager gestisce le funzioni dello shop
public class ShopManager : MonoBehaviour
{
    [SerializeField] private Button closeShop, item1, item2, item3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //listeners
        closeShop.onClick.AddListener(CloseShop);
    }



    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void CloseShop()
    {
        Debug.Log("Uscire dal negozio!");

        // Salva il nome dello spawn point nel GameController prima di cambiare scena
        if (GameController.Instance != null)
        {
            GameController.Instance.nextPlayerSpawnName = "Spawn3";
        }
        else
        {
            Debug.LogWarning("GameController.Instance non trovato nella scena!");
        }
        
        SoundEffectManager.Play("ButtonClick");
        SceneController.Instance
            .NewTransition()
            .Unload(SceneDatabase.Slots.SessionContent)
            .Load(SceneDatabase.Slots.SessionContent, SceneDatabase.Scenes.Level)
            .WithOverlay()
            .WithClearUnusedAssets()
            .Perform();
    }
}
