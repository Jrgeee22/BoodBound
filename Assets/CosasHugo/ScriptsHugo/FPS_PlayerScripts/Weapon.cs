using UnityEngine;
using System.Collections;

public class Weapon : MonoBehaviour
{
    public enum FireMode
    {
        Semi,
        Auto,
        Pump
    }

    [Header("Weapon Settings")]
    public FireMode fireMode;

    public int damage;
    public float fireRate;

    [Header("Ammo")]
    public int magazineSize;
    public int currentAmmo;
    public int reserveAmmo;
    public int maxReserveAmmo;
    public int ammoPickupAmount;
    public float reloadTime;
    private bool isReloading = false;

    private float fireTimer;
    private bool canShoot = true;
    
    public Transform playerCamera;
    public float shootRange;
    
    public UIManager uiManager;
    
    public ParticleSystem muzzleFlash;
    
    [Header("Rocket launcher")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public bool isRocketLauncher;
    
    [Header("Grenade")]
    public GameObject grenadePrefab;
    public Transform throwPoint;
    public bool isGrenade;

    private void Awake()
    {
        currentAmmo = magazineSize;
        
        maxReserveAmmo = reserveAmmo;
    }

    private void Update()
    {
        if (fireTimer > 0)
        {
            fireTimer -= Time.deltaTime;
        }
        
        if (fireMode == FireMode.Auto)
        {
            if (FPS_InputManager.Instance.IsShooting())
            {
                Shoot();
            }
        }
    }

    public void Shoot()
    {
        if (!canShoot || isReloading || fireTimer > 0 || currentAmmo <= 0) return;
        
        muzzleFlash.Play();
        
        currentAmmo--;
        uiManager.UpdateAmmo(currentAmmo, reserveAmmo);
        
        fireTimer = fireRate;
        
        if (isRocketLauncher && projectilePrefab != null)
        {
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        }
        if (isGrenade && grenadePrefab != null)
        {
            Instantiate(grenadePrefab, throwPoint.position, throwPoint.rotation);
        }
        else
        {
            Ray ray = new Ray(playerCamera.position, playerCamera.forward);

            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, shootRange))
            {
                /*CubeTarget target = hit.collider.GetComponent<CubeTarget>();
                
                if (target != null)
                {
                    target.TakeDamage(damage, ray.direction);
                }
                
                */
            }
        }
    }

    public void Reload()
    {
        if (isReloading || currentAmmo == magazineSize || reserveAmmo <= 0)
        {
            return;
        }

        StartCoroutine(ReloadCoroutine());
    }
    
    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        canShoot = false;

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = magazineSize - currentAmmo;

        if (reserveAmmo >= ammoNeeded)
        {
            currentAmmo += ammoNeeded;
            reserveAmmo -= ammoNeeded;
        }
        else
        {
            currentAmmo += reserveAmmo;
            reserveAmmo = 0;
        }

        uiManager.UpdateAmmo(currentAmmo, reserveAmmo);

        canShoot = true;
        isReloading = false;
    }
    
    public bool AddAmmoFromPickup()
    {
        if (reserveAmmo >= maxReserveAmmo)
        {
            return false;
        }

        reserveAmmo += ammoPickupAmount;
        
        if (reserveAmmo > maxReserveAmmo)
        {
            reserveAmmo = maxReserveAmmo;
        }

        uiManager.UpdateAmmo(currentAmmo, reserveAmmo);

        return true;
    }
}
