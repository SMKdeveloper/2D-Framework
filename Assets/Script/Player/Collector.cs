using UnityEngine;

    /* !Questo permette al giocatore di raccogliere gli oggetti facendo partire il giusto Collect di ogni IItem
    * tramite eventi poi andranno a comunicare con le giuste classi vedi Gem - PlayerData
     * speed - playercontroller
     * health - player health
    */
public class Collector : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D collision)
    {
        IItem item = collision.gameObject.GetComponent<IItem>();
        if (item != null)
        {
            item.Collect();
        }
        
        ItemDataPickup itemData = collision.gameObject.GetComponent<ItemDataPickup>();
        if (itemData != null)
        {
            itemData.Collect(); 
        }
    }
}
