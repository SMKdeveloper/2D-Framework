using UnityEngine;

public class Bullet : MonoBehaviour
{
   private DamageInfo damageData;

   public void Setup(DamageInfo info)
   {
      damageData = info;
   }

   private void OnTriggerEnter2D(Collider2D collision)
   {
      // Controlla se abbiamo colpito un nemico
      if (collision.CompareTag("Enemy"))
      {
         if (collision.TryGetComponent<Enemy>(out Enemy enemy))
         {
            // Passa l'intera struttura del danno al nemico
            enemy.TakeDamage(damageData);
         }

         // Riproduci un effetto sonoro di impatto ed elimina il proiettile
         SoundEffectManager.Play("BulletImpact");
         Destroy(gameObject);
      }
   }
}
