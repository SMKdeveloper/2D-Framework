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
    void Start()
    {
        ResetHealth();
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        GameController.OnReset += ResetHealth;
        HealthItem.OnHealthCollect += Heal;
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
        healthUI.UpdateHearths(currentHealth);
    }

    //damage methods
    private void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthUI.UpdateHearths(currentHealth);

        //flash red
        StartCoroutine(FlashRed());
        if (currentHealth <= 0)
        {
            //player is dead
            onPlayerDied.Invoke();
            Debug.Log("DIED");
        }
    }

    void ResetHealth()
    {
        currentHealth = maxHealth;
        healthUI.SetMaxHearts(maxHealth);
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
    }
}
