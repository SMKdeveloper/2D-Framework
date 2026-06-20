using System;
using UnityEngine;


public class Gem : MonoBehaviour, IItem
{
    public static event Action<int> onGemCollect;
    public int value = 5;
    public void Collect()
    {
        onGemCollect.Invoke(value);
        SoundEffectManager.Play("Gem");
        Destroy(gameObject);
    }
}
