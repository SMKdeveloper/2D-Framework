using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("SHOOT SETTINGS")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float projectileSpeed = 15f;
    
    [Header("AMMO INVENTORY (PREFABS)")]
    // Una lista di prefab di proiettili diversi (es. Prefab_Normal, Prefab_Fire, Prefab_Ice)
    [SerializeField] private List<GameObject> unlockedProjectilePrefabs = new();
    private int _currentAmmoIndex = 0;
    
    // Eventuale moltiplicatore globale del danno del giocatore (es. +1 danno permanente)
    private float _playerDamageModifier = 0f;
    
    private float _nextFireTime;
    private bool _isShootingPressed;
    private Vector2 _lastGamepadAimDirection = Vector2.right;
    
    [Header("DAMAGE SETTINGS")]
    [SerializeField] private DamageInfo bulletDamageData;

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

    private void StartShooting() => _isShootingPressed = true;
    private void StopShooting() => _isShootingPressed = false;

    private void Update()
    {
        if (unlockedProjectilePrefabs.Count == 0) return;
        
        if (_isShootingPressed && Time.timeSinceLevelLoad >= _nextFireTime)
        {
            Vector2 shootDirection = GetLookDirection();
            Shoot(shootDirection);
            _nextFireTime = Time.timeSinceLevelLoad + fireRate;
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
        if (firePoint == null) return;
        GameObject activePrefab = unlockedProjectilePrefabs[_currentAmmoIndex];
        if (activePrefab == null) return;

        GameObject projectile = Instantiate(activePrefab, firePoint.position, Quaternion.identity);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        //damage data dal prefab
        // Se il giocatore ha un potenziamento attivo, modifichiamo al volo il proiettile appena nato
        if (_playerDamageModifier > 0f)
        {
            if (projectile.TryGetComponent<Bullet>(out Bullet bulletComponent))
            {
                DamageInfo currentInfo = bulletComponent.GetDamageData();
                currentInfo.amount += _playerDamageModifier; // Aggiunge il bonus del giocatore al danno del proiettile
                bulletComponent.Setup(currentInfo);
            }
        }
        
        if (projectile.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = direction * projectileSpeed;
            Debug.Log($"[SHOOT] Spawnato proiettile con successo! Direzione: {direction}");
        }
        else
        {
            Debug.LogError("[SHOOT] ERRORE: Il Prefab del proiettile NON ha un componente Rigidbody2D addosso!");
        }
    }
}