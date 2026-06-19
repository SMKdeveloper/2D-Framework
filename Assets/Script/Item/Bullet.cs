using UnityEngine;

public class Bullet : MonoBehaviour
{
   public int bulletDamage = 1;

   private void OnTriggerEnter2D(Collider2D collision)
   {
      Enemy enemy = collision.GetComponent<Enemy>();
      if (enemy)
      {
         Debug.Log("Enemy Founded");
         enemy.TakeDamage(1);
         Destroy(gameObject);
      }
   }
}
