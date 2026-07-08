using UnityEngine;
using Unity.Cinemachine;

//Questo manager gestisce le necessità del livello alla partenza
public class LevelManager : MonoBehaviour
{
    [Header("Inseguimento Telecamera")]
    [Tooltip("Trascina qui la CinemachineCamera presente in questo livello")]
    [SerializeField] private CinemachineCamera levelVirtualCamera;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //Muove il giocatore nella posizione iniziale al caricamento del livello
        // Trova il giocatore e lo spawn point
        GameObject player = GameObject.FindWithTag("Player");
        GameObject spawnPoint = GameObject.Find(GameController.Instance.nextPlayerSpawnName);

        if (player != null && spawnPoint != null)
        {
            // Muove il giocatore
            // Se usi il CharacterController, disabilitalo temporaneamente prima del Move
            player.transform.position = spawnPoint.transform.position;
            player.transform.rotation = spawnPoint.transform.rotation;
            
            // Configura la Telecamera in modo che segua il giocatore nella scena persistente
            if (levelVirtualCamera != null)
            {
                // Assegniamo il transform del giocatore alla telecamera
                levelVirtualCamera.Follow = player.transform;
                levelVirtualCamera.LookAt = player.transform; // Opzionale, serve se la camera deve anche ruotare per guardare il player

                // Forza la telecamera a posizionarsi IMMEDIATAMENT sul giocatore senza fare transizioni fluide dal vecchio punto in cui si trovava.
                levelVirtualCamera.ForceCameraPosition(spawnPoint.transform.position, spawnPoint.transform.rotation);
            }
            else
            {
                Debug.LogWarning("[LevelManager] Virtual Camera non assegnata nell'Inspector!");
            }
            
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
