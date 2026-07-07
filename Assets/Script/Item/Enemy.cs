using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

//classe che definisce il nemico
public class Enemy : MonoBehaviour
{
    private Transform player;
    public float chaseSpeed = 2f;
    public float jumpForce = 2f;
    
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool shouldJump;

    public int damage = 1;
    
    public float maxHealth = 3;
    private float currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color ogColor;
    
    //malus check
    private bool isBurning = false;
    private bool isPoisoned = false;
    
    //Loot Table
    [Header("Loot")]
    public List<LootItem> lootTable = new List<LootItem>();

    public static event Action OnEnemyDeath;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        ogColor = spriteRenderer.color;
    }

    // Update is called once per frame
    void Update()
    {
        //is Grounded?
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 1f, groundLayer);
        
        //Player Direction
        float direction = Mathf.Sign(player.position.x - transform.position.x);
        
        //Player above detection
        bool isPlayerAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f, 1 << player.gameObject.layer);

        if (isGrounded)
        {
            //chase player
            rb.linearVelocity = new Vector2(direction * chaseSpeed, rb.linearVelocity.y);
            
            //salta se c'è un buco di fronte
            //o se c'è il giocatore o una piattaforma sopra di lui
            
            //if Ground
            RaycastHit2D groundInFront = Physics2D.Raycast(transform.position, new Vector2(direction, 0), 2f, groundLayer);
            //se c'è un buco
            RaycastHit2D gapAhead = Physics2D.Raycast(transform.position + new Vector3(direction, 0, 0), Vector2.down, 2f, groundLayer);
            //piattaforma sorpa
            RaycastHit2D platformAbove = Physics2D.Raycast(transform.position, Vector2.up, 2f, groundLayer);

            if (!groundInFront.collider && !gapAhead.collider)
            {
                shouldJump = true;
            }
            else if (isPlayerAbove && platformAbove.collider)
            {
                shouldJump = true;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isGrounded && shouldJump)
        {
            shouldJump = false;
            Vector2 direction = (player.position - transform.position).normalized;
            
            Vector2 jumpDirection = direction * jumpForce;
            rb.AddForce(new Vector2(jumpDirection.x, jumpForce), ForceMode2D.Impulse);
        }
    }

    public void TakeDamage(DamageInfo damage)
    {
         Debug.Log("TakeDamage");
        currentHealth -= damage.amount;
        StartCoroutine(FlashWhite());
        if (currentHealth <= 0)
        {
            Die();
            return;
        }
        
        switch (damage.type)
        {
            case DamageType.Fire:
                if (!isBurning) StartCoroutine(BurnRoutine(3f, 5f)); // 5 danni al secondo per 3 secondi
                break;

            case DamageType.Ice:
                StartCoroutine(FreezeRoutine(2f, 0.5f)); // Rallenta del 50% per 2 secondi
                break;

            case DamageType.Poison:
                if (!isPoisoned) StartCoroutine(PoisonRoutine(5f, 2f)); // 2 danni al secondo per 5 secondi
                break;

            case DamageType.Normal:
            default:
                // Nessun malus particolare, solo danno base
                break;
        }
    }

    private IEnumerator FlashWhite()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = ogColor;
    }
    
    // --- COROUTINE PER I MALUS ---

    private IEnumerator BurnRoutine(float duration, float damagePerSecond)
    {
        isBurning = true;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            currentHealth -= damagePerSecond;
            if (currentHealth <= 0) { Die(); yield break; }
            yield return new WaitForSeconds(1f);
            elapsed += 1f;
        }
        isBurning = false;
    }

    private IEnumerator FreezeRoutine(float duration, float speedMultiplier)
    {
        // Esempio: Se hai uno script di movimento sul nemico, riduci la sua velocità
        // enemyMovement.speed = baseSpeed * speedMultiplier;
        Debug.Log("Nemico Rallentato!");

        yield return new WaitForSeconds(duration);

        // Ripristina la velocità base
        // enemyMovement.speed = baseSpeed;
        Debug.Log("Fine rallentamento.");
    }

    private IEnumerator PoisonRoutine(float duration, float damagePerSecond)
    {
        isPoisoned = true;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            currentHealth -= damagePerSecond;
            if (currentHealth <= 0) { Die(); yield break; }
            yield return new WaitForSeconds(1f);
            elapsed += 1f;
        }
        isPoisoned = false;
    }

    // metodo che gestisce la morte del nemico
    void Die()
    {
        //check Loot Table
        //Spawn Item
        foreach (LootItem lootItem in lootTable)
        {
            if (Random.Range(0f, 100f) <= lootItem.dropChange)
            {
                InstantiateLoot(lootItem.itemPrefab);
            }

            break; //in modo da far droppare un unico oggetto, in caso contrario basta eliminare il break
        }
        Destroy(gameObject);
        OnEnemyDeath();
    }

    void InstantiateLoot(GameObject loot)
    {
        if (loot)
        {
            GameObject droppedLoot = Instantiate(loot, transform.position, Quaternion.identity);
            
            droppedLoot.GetComponent<SpriteRenderer>().color = Color.blue;
        }
    }
}
