
using UnityEngine;

//Questo manager gestisce le necessità del livello
public class LevelManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Muove il giocatore nella posizione iniziale al caricamento del livello
        GameObject player = GameObject.FindWithTag("Player");
        GameObject spawnPoint = GameObject.Find(GameController.Instance.nextPlayerSpawnName);

        if (player != null && spawnPoint != null)
        {
            // Se usi il CharacterController, disabilitalo temporaneamente prima del Move
            player.transform.position = spawnPoint.transform.position;
            player.transform.rotation = spawnPoint.transform.rotation;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
