using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new LootTable", menuName = "Scriptable Objects/LootTable")]
public class LootTable : ScriptableObject
{
    public List<LootItem> items = new List<LootItem>();
    public bool dropOnlyOneItem = true;

    public void SpawnLoot(Vector3 spawnPosition)
    {
        foreach (LootItem item in items)
        {
            if (item.itemPrefab == null) continue;

            if (Random.Range(0f, 100f) <= item.dropChance)
            {
                Instantiate(item.itemPrefab, spawnPosition, Quaternion.identity);
                
                if (dropOnlyOneItem)
                    break;
            }
        }
    }
}
