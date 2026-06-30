using UnityEngine;
using UnityEngine.InputSystem;

//questa classe permette al giocatore di sparere
public class PlayerShoot : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 20f;
    
    [Header("Fire Rate Settings")]
    public float fireRate = 0.5f; // Tempo di attesa tra un colpo e l'altro (in secondi)
    private float nextFireTime = 0f;
    private bool isHoldingShoot = false;
    
    [Header("Current Damage Config")]
    public DamageInfo currentDamage; // Puoi cambiarlo a runtime (es. cambiando arma)
    
    private InputSystem_Actions _actions;
    void Awake()
    {
        _actions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        //attivare InputSystem Player
        _actions.Player.Enable();
        // Rileva quando il tasto viene premuto e quando viene rilasciato
        _actions.Player.Shoot.performed += OnShootPressed;
        _actions.Player.Shoot.canceled += OnShootReleased;
        
        
    }

    void OnDisable()
    {
        //disattivare InputSystem Player
        _actions.Player.Disable();
        _actions.Player.Shoot.performed -= OnShootPressed;
        _actions.Player.Shoot.canceled -= OnShootReleased;
    }
    
        
    private void OnShootPressed(InputAction.CallbackContext context) => isHoldingShoot = true;
    private void OnShootReleased(InputAction.CallbackContext context) => isHoldingShoot = false;

    void Update()
    {
        // Se il giocatore tiene premuto il tasto ed è passato il tempo di cooldown
        if (isHoldingShoot && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate; // Imposta il prossimo momento utile per sparare
        }
    }
    
    void Shoot()
    {
        if (Camera.main == null) return;
        
        // Calcolo direzione mouse
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePosition.z = 0f; // Forziamo lo zero in 2D
        Vector3 shootDirection = (mousePosition - transform.position).normalized;
        
        // Istanzia il proiettile nella stessa scena del giocatore (Risolve il problema multi-scena!)
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity, this.transform.parent);
        // Configura la velocità
        if (bullet.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = new Vector2(shootDirection.x, shootDirection.y) * bulletSpeed;
        }
        
        // --- PASSA I DATI DEL DANNO AL PROIETTILE ---
        if (bullet.TryGetComponent<Bullet>(out Bullet bulletScript))
        {
            bulletScript.Setup(currentDamage);
        }
        
        //distruggi il proiettile dopo 2 secondi da quando è stato sparato
        Destroy(bullet, 2f);
    }
}
