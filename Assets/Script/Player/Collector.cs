using UnityEngine;

public class Collector : MonoBehaviour
{
    private int money;
    void OnEnable()
    {
        Gem.onGemCollect += UpdateWallet;
    }

    void OnDisable()
    {
        Gem.onGemCollect -= UpdateWallet;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        IItem item = collision.gameObject.GetComponent<IItem>();
        if (item != null)
        {
            item.Collect();
        }
    }
    
    //METODI MONEY MANAGER
    private void UpdateWallet(int value)
    {
        money += value;
        Debug.Log("Wallet Updated: " + money);
    }
}
