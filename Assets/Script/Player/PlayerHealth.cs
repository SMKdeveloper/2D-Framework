using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    
    public HealthUI healthUI;
    
    private SpriteRenderer spriteRenderer;
    
    public static event Action onPlayerDied;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        GameController.OnReset += ResetHealth;
        HealthItem.OnHealthCollect += Heal;
    }

    void OnDisable()
    {
        GameController.OnReset -= ResetHealth;
        HealthItem.OnHealthCollect -= Heal;
    }
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ResetHealth();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy)
        {
            //SoundEffectManager.Play("PlayerHit"); in caso volessimo aggiungere un suono
            TakeDamage(enemy.damage);
        }
        Trap trap = collision.GetComponent<Trap>();
        if (trap && trap.damage > 0)
        {
            TakeDamage(trap.damage);
        }
    }
    
    //heal function
    void Heal(int amount)
    {
        //logic
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        //update UI
        healthUI.UpdateHearts(currentHealth);
    }

    //damage methods
    private void TakeDamage(int damage)
    {
        currentHealth -= damage;
        // Controllo sicurezza
        if (healthUI != null)
        {
            healthUI.UpdateHearts(currentHealth);
        }
        //flash red
        StartCoroutine(FlashRed());
        if (currentHealth <= 0)
        {
            //player is dead
            onPlayerDied?.Invoke(); // L'uso di ?. evita crash se non ci sono ascoltatori
            Debug.Log("DIED");
        }
    }

    void ResetHealth()
    {
        //controllo sicurezza
        if (healthUI != null)
        {
            healthUI.SetMaxHearts(maxHealth);
        }
        else
        {
            Debug.Log("No health found");
        }
        currentHealth = maxHealth;
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
    }
}
