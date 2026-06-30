using System;
using UnityEngine;

//in questo script conteremo tutti i dati fondamentali del giocatore compreso l'inventario
public class PlayerDataManager : MonoBehaviour
{
    private int money;
    
    //dati del possesso delle tre chiavi necessarie
    private bool key1 = false;
    private bool key2 = false;
    private bool key3 = false;
    
    public static event Action<int> onMoneyChange;
    private void OnEnable()
    {
        Gem.onGemCollect += UpdateMoney;
    }

    private void OnDisable()
    {
        Gem.onGemCollect -= UpdateMoney;
    }
    
    private void UpdateMoney(int value)
    {
        money += value;
        Debug.Log("You have: " + money);
        onMoneyChange?.Invoke(money);
    }
}
