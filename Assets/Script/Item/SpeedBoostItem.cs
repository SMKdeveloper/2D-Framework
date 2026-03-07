using UnityEngine;
using System;
public class SpeedBoostItem : MonoBehaviour, IItem
{
    public float speedMultiplier = 1.5f;
    
    public static event Action<float> onSpeedBoost;
    public void Collect()
    {
        //Let PlayerController script know
        onSpeedBoost.Invoke(speedMultiplier);
        Destroy(this.gameObject);
    }
}
