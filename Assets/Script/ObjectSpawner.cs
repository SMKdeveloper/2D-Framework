using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ObjectSpawner : MonoBehaviour
{
    public enum ObjectType { SmallGem, BigGem, Enemy }

    [Header("Tilemaps")]
    [Tooltip("La Tilemap del terreno su cui si può camminare")]
    public Tilemap groundTilemap;
    [Tooltip("Tutte le Tilemap che contengono ostacoli o muri dove NON si deve spawnare")]
    public Tilemap[] obstacleTilemaps;
    
    [Header("Controlli di Collisione Fisica")]
    [Tooltip("LayerMask per evitare di spawnare sopra oggetti rigidi/muri fisici (es. Obstacles, Player)")]
    public LayerMask obstacleLayerMask;
    public float checkRadius = 0.4f;
    
    [Header("Impostazioni Spawn Platformer")]
    [Tooltip("Offset verticale opzionale per regolare l'altezza precisa (es. 0 per allineamento al centro della cella d'aria)")]
    public float yOffset = 0f;
    
    [Header("Impostazioni Spawn")]
    public GameObject[] objectPrefabs; //0=smallGem, 1=BigGem, 2=Enemy
    public float bigGemProbability = 0.5f; //50% change of spawning a big gem
    public float enemyProbability = 0.1f;
    public int maxObjects = 10;
    public float gemLifeTime = 10f; 
    public float spawnInterval = 0.5f;
    
    private List<Vector3> validSpawnPositions = new List<Vector3>();
    private List<GameObject> spawnObjects = new List<GameObject>();
    private bool isSpawning = false;
    
    void Start()
    {
        //Trova posizioni valide per lo spawn
        GatherValidPositions();
        StartCoroutine(SpawnObjectsIfNeeded());
    }
    
    void Update()
    {

        if (!isSpawning && ActiveObjectsCount() < maxObjects)
        {
            StartCoroutine(SpawnObjectsIfNeeded());
        }
    }
    
    
    private int ActiveObjectsCount()
    {
        spawnObjects.RemoveAll(item => item == null);
        return spawnObjects.Count;
    }

    //Metodo che controlla se la posizione è già occupata
    private bool PositionIsOccupied(Vector3 positionToCheck)
    {
        // Controlla se c'è già un oggetto spawnato nelle vicinanze
        bool hasSpawnedObject = spawnObjects.Any(checkObj => checkObj && Vector3.Distance(checkObj.transform.position, positionToCheck) < 0.8f);
        if (hasSpawnedObject) return true;

        // Controlla se c'è un collider fisico (Player, nemico, ostacolo)
        Collider2D hit = Physics2D.OverlapCircle(positionToCheck, checkRadius, obstacleLayerMask);
        return hit != null;
    }
    
    private bool PositionHasObject(Vector3 positionToCheck)
    {
        return spawnObjects.Any(checkObj => checkObj && Vector3.Distance(checkObj.transform.position, positionToCheck) < 1.0f);
    }

    //sceglie un oggetto randomico dalla lista da far spawnare
    private ObjectType RandomObjectType()
    {
        float randomChoiche = Random.value;

        if (randomChoiche <= enemyProbability)
        {
            return ObjectType.Enemy;
        }
        else if (randomChoiche <= (enemyProbability + bigGemProbability))
        {
            return ObjectType.BigGem;
        }
        else
        {
            return ObjectType.SmallGem;
        }
    }
    
    //metodo per lo spawn di nemici e oggetti
    private void SpawnObject()
    {
        if (validSpawnPositions.Count == 0) return;

        // Filtra in tempo reale solo le posizioni al momento non occupate
        List<Vector3> availablePositions = validSpawnPositions.Where(pos => !PositionIsOccupied(pos)).ToList();
        
        if (availablePositions.Count == 0)
        {
            Debug.LogWarning("[ObjectSpawner] Nessuna posizione libera disponibile al momento!");
            return;
        }
        
        int randomIndex = Random.Range(0, availablePositions.Count);
        Vector3 spawnPosition = availablePositions[randomIndex];

        ObjectType objectType = RandomObjectType();
        GameObject newObj = Instantiate(objectPrefabs[(int)objectType], spawnPosition, Quaternion.identity, transform);
        spawnObjects.Add(newObj);
        
        if (objectType != ObjectType.Enemy)
        {
            StartCoroutine(DestroyObjectAfterTime(newObj, gemLifeTime));
        }
    }

    private IEnumerator DestroyObjectAfterTime(GameObject obj, float time)
    {
        yield return new WaitForSeconds(time);

        if (obj != null)
        {
            spawnObjects.Remove(obj);
            Destroy(obj);
        }
    }
    private IEnumerator SpawnObjectsIfNeeded()
    {
        isSpawning = true;
        while (ActiveObjectsCount() < maxObjects)
        {
            SpawnObject();
            yield return new WaitForSeconds(spawnInterval);
        }
        isSpawning = false;
    }
    
    private void GatherValidPositions()
    {
        validSpawnPositions.Clear();
        if (groundTilemap == null)
        {
            Debug.LogError("[ObjectSpawner] Assegna la groundTilemap nell'Inspector!");
            return;
        }

        BoundsInt boundsInt = groundTilemap.cellBounds;

        for (int x = boundsInt.xMin; x < boundsInt.xMax; x++)
        {
            for (int y = boundsInt.yMin; y < boundsInt.yMax; y++)
            {
                Vector3Int airCellPos = new Vector3Int(x, y, 0);          // La posizione dove starà il nemico (aria)
                Vector3Int groundCellBelow = new Vector3Int(x, y - 1, 0); // Il blocco di terreno subito sotto

                // Controlli da eseguire:
                // 1. Deve esserci una tile di terreno SOTTO
                // 2. NON deve esserci terreno nella cella CORRENTE
                if (groundTilemap.HasTile(groundCellBelow) && !groundTilemap.HasTile(airCellPos))
                {
                    Vector3 worldPos = groundTilemap.GetCellCenterWorld(airCellPos);
                    worldPos.y += yOffset;

                    // Controlliamo che questa casella non contenga un ostacolo
                    bool isObstacle = false;
                    if (obstacleTilemaps != null)
                    {
                        foreach (Tilemap obstacleMap in obstacleTilemaps)
                        {
                            if (obstacleMap != null)
                            {
                                Vector3Int obstacleCellPos = obstacleMap.WorldToCell(worldPos);
                                if (obstacleMap.HasTile(obstacleCellPos))
                                {
                                    isObstacle = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (isObstacle) continue;

                    // Escludiamo se c'è un collider solido pre-esistente
                    if (Physics2D.OverlapCircle(worldPos, checkRadius, obstacleLayerMask) != null)
                    {
                        continue;
                    }

                    validSpawnPositions.Add(worldPos);
                }
            }
        }

        Debug.Log($"[ObjectSpawner] Trovate {validSpawnPositions.Count} posizioni valide per lo spawn.");
    }
    
    // Disegna pallini verdi nella finestra Scene per verificare visivamente le posizioni valide
    private void OnDrawGizmosSelected()
    {
        if (validSpawnPositions == null) return;
        Gizmos.color = Color.green;
        foreach (Vector3 pos in validSpawnPositions)
        {
            Gizmos.DrawWireSphere(pos, 0.2f);
        }
    }
}
