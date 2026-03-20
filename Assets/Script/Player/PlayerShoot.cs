using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 50f;
    private InputSystem_Actions _actions;
    void Awake()
    {
        _actions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.Player.Enable();
        //Quando l' [Nome] viene performata un metodo viene associato
        _actions.Player.Shoot.performed += Shoot;
        
        
        //check di quando l'azione smette di essere eseguita
        _actions.Player.Shoot.canceled += Shoot;
        
        
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.Player.Disable();
        
        //Quando l' [Nome] viene performata un metodo viene dissociato
        _actions.Player.Shoot.performed -= Shoot;
    }

    void Shoot(InputAction.CallbackContext context)
    {
        //get Mouse position
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        
        //direction from us to mouse
        Vector3 shootDirection = (mousePosition - transform.position).normalized;
        
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(shootDirection.x, shootDirection.y) * bulletSpeed;
        //distruggi il proiettile dopo 2 secondi da quando è stato sparato
        Destroy(bullet, 2f);
    }
}
