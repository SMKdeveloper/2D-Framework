using System;
using UnityEngine;


public class Gem : MonoBehaviour, IItem
{
    public int value = 5;
    public void Collect()
    {
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.AddMoney(value);
        }
        SoundEffectManager.Play("Gem");
        Destroy(gameObject);
    }
}
