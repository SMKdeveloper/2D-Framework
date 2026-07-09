using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    //Singleton
    public static PlayerHealth Instance { get; private set; }
    public int maxHealth = 3;
    private int _currentHealth;
    
    [Header("UI Reference")]
    [Tooltip("Trascina qui l'oggetto HealthUI dalla tua scena persistente")]
    public HealthUI healthUI;
    
    private SpriteRenderer _spriteRenderer;
    public static event Action onPlayerDied;
    
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void OnEnable()
    {
        HealthItem.OnHealthCollect += Heal;
    }

    void OnDisable()
    {
        HealthItem.OnHealthCollect -= Heal;
    }
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        ResetHealth();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy)
        {
            SoundEffectManager.Play("PlayerHit");
            TakeDamage(enemy.damage);
        }
        Trap trap = collision.GetComponent<Trap>();
        if (trap && trap.damage > 0)
        {
            SoundEffectManager.Play("PlayerHit");
            TakeDamage(trap.damage);
        }
    }
    
    //heal function
    void Heal(int amount)
    {
        //logic
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
        //update UI
        if (healthUI != null) healthUI.UpdateHearts(_currentHealth);
    }

    //damage methods
    private void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        if (healthUI != null) healthUI.UpdateHearts(_currentHealth); // Controllo sicurezza
        
        //flash red
        StartCoroutine(FlashRed());
        if (_currentHealth <= 0)
        {
            //player is dead
            onPlayerDied?.Invoke(); // L'uso di ?. evita crash se non ci sono ascoltatori
            Debug.Log("DIED");
        }
    }

    public void ResetHealth()
    {
        _currentHealth = maxHealth;
        if (healthUI != null)
        {
            healthUI.SetMaxHearts(maxHealth);
            healthUI.UpdateHearts(_currentHealth);
        }
        else
        {
            Debug.LogError("[PlayerHealth] HealthUI non assegnato nell'Inspector!");
        }
    }

    private IEnumerator FlashRed()
    {
        _spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        _spriteRenderer.color = Color.white;
    }
}
