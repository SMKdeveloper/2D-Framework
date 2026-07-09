using UnityEngine;

    /* * Questo componente va sul Prefab del giocatore.
     * Gestisce la raccolta di qualsiasi oggetto che implementi l'interfaccia IItem
     * in modo centralizzato e sicuro.
     */
    /* !Questo permette al giocatore di raccogliere gli oggetti facendo partire il giusto Collect di ogni IItem
    * tramite eventi poi andranno a comunicare con le giuste classi vedi Gem - PlayerData
     * speed - playercontroller
     * health - player health
    */
public class Collector : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // CASSA DI SICUREZZA PER IL BUG DELLA FISICA:
        // Se il collider è già stato disattivato da un'altra collisione in questo frame,
        // usciamo immediatamente per evitare calcoli doppi!
        if (!collision.enabled) return;
        
        // 1. Cerchiamo se l'oggetto toccato possiede l'interfaccia IItem
        IItem item = collision.gameObject.GetComponent<IItem>();
        
        if (item != null)
        {
            // SOLUZIONE BUG FISICA (Multi-Collider):
            // Disabilitiamo immediatamente il collider dell'oggetto appena raccolto.
            // Anche se Unity lo distruggerà fisicamente solo a fine frame, disattivando il collider ADESSO
            // impediamo agli altri collider del Player (es. piedi/corpo) di riattivare questo script.
            collision.enabled = false;

            // Eseguiamo il metodo Collect originale dell'oggetto.
            // Funzionerà perfettamente sia per Gem che per ItemDataPickup perché entrambi sono "IItem"!
            item.Collect();
            
            Debug.Log($"[COLLECTOR] Raccolto con successo l'oggetto: {collision.gameObject.name}");
        }
    }
}
