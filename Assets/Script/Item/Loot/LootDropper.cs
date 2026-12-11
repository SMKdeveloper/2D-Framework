using System.Collections.Generic;
using UnityEngine;

//permette la gestione del loot di un gameobject a cui è attaccato
public class LootDropper : MonoBehaviour
{
    [SerializeField] private LootTable lootTable;
    private Enemy _enemy;

    private void Awake()
    {
        // Se attached a un nemico, si iscrive automaticamente alla sua morte
        _enemy = GetComponent<Enemy>();
    }

    private void OnEnable()
    {
        if (_enemy != null)
            _enemy.OnDied += DropLoot;
    }

    private void OnDisable()
    {
        if (_enemy != null)
            _enemy.OnDied -= DropLoot;
    }

    // Metodo pubblico: può essere chiamato anche da un UnityEvent o da una cassa distruttibile
    public void DropLoot()
    {
        if (lootTable != null)
            lootTable.SpawnLoot(transform.position);
    }
}
