using UnityEngine;

public class Bullet : MonoBehaviour
{
   [Header("BASE DAMAGE SETTINGS (On Prefab)")]
   // Definisci questi dati direttamente sull'Inspector del Prefab del proiettile
   [SerializeField] private DamageInfo baseDamageData;

   public void Setup(DamageInfo customInfo)
   {
      // Sovrascrive i dati base se il Player passa modificatori (es. Power-Up temporanei)
      baseDamageData = customInfo;
   }

   // Se il player non chiama Setup(), il proiettile userà semplicemente i suoi dati base impostati nel prefab
   public DamageInfo GetDamageData() => baseDamageData;
   private void OnTriggerEnter2D(Collider2D collision)
   {
      // Controlla se abbiamo colpito un nemico
      if (collision.CompareTag("Enemy"))
      {
         if (collision.TryGetComponent<Enemy>(out Enemy enemy))
         {
            // Passa l'intera struttura del danno al nemico
            enemy.TakeDamage(baseDamageData);
         }

         // Riproduci un effetto sonoro di impatto ed elimina il proiettile
         SoundEffectManager.Play("BulletImpact");
         Destroy(gameObject);
      }
   }
}
