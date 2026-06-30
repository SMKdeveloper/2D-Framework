public enum DamageType { Normal, Fire, Ice, Poison }

[System.Serializable]
public struct DamageInfo
{
    public float amount;
    public DamageType type;
}
