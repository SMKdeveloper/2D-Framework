using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("SHOOT SETTINGS")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float projectileSpeed = 15f;
    
    private float _nextFireTime;
    private bool _isShootingPressed;
    private Vector2 _lastGamepadAimDirection = Vector2.right;

    private void OnEnable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnShootPerformed += StartShooting;
            InputManager.Instance.OnShootCanceled += StopShooting;
            Debug.Log("[SHOOT] Iscritto con successo agli eventi dell'InputManager.");
        }
        else
        {
            Debug.LogError("[SHOOT] Impossibile iscriversi: InputManager.Instance è NULL!");
        }
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
        {
            InputManager.Instance.OnShootPerformed -= StartShooting;
            InputManager.Instance.OnShootCanceled -= StopShooting;
        }
    }

    private void StartShooting() 
    {
        _isShootingPressed = true;
        Debug.Log("[SHOOT] -> Il tasto di sparo è stato PREMUTO!");
    }
    
    private void StopShooting() 
    {
        _isShootingPressed = false;
        Debug.Log("[SHOOT] -> Il tasto di sparo è stato RILASCIATO!");
    }

    private void Update()
    {
        if (_isShootingPressed)
        {
            // Log continuo per vedere se l'Update riconosce la pressione
            Debug.Log($"[SHOOT] Tentativo di sparo. Tempo attuale: {Time.timeSinceLevelLoad}, Prossimo sparo ammesso: {_nextFireTime}");
            
            if (Time.timeSinceLevelLoad >= _nextFireTime)
            {
                Vector2 shootDirection = GetLookDirection();
                Shoot(shootDirection);
                _nextFireTime = Time.timeSinceLevelLoad + fireRate;
            }
        }
    }

    private Vector2 GetLookDirection()
    {
        if (InputManager.Instance != null && InputManager.Instance.CurrentControlScheme == "Gamepad")
        {
            Vector2 stickInput = InputManager.Instance.AimInput;
            if (stickInput.sqrMagnitude > 0.04f) 
            {
                _lastGamepadAimDirection = stickInput.normalized;
            }
            return _lastGamepadAimDirection;
        }
        
        if (Camera.main != null && Mouse.current != null)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
            float zDistance = transform.position.z - Camera.main.transform.position.z;
            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, zDistance));
            return ((Vector2)mouseWorldPos - (Vector2)transform.position).normalized;
        }

        return transform.right;
    }

    private void Shoot(Vector2 direction)
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("[SHOOT] ERRORE: Non hai assegnato il Prefab del proiettile nell'Inspector!");
            return;
        }
        if (firePoint == null)
        {
            Debug.LogError("[SHOOT] ERRORE: Non hai assegnato il FirePoint nell'Inspector!");
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        if (projectile.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            // Se usi una versione di Unity precedente alla 2023, cambia linearVelocity in velocity
            rb.linearVelocity = direction * projectileSpeed;
            Debug.Log($"[SHOOT] Spawnato proiettile con successo! Direzione: {direction}");
        }
        else
        {
            Debug.LogError("[SHOOT] ERRORE: Il Prefab del proiettile NON ha un componente Rigidbody2D addosso!");
        }
    }
}