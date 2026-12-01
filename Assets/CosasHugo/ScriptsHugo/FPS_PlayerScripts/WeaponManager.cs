using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapons")]
    public Transform weaponHolder;
    public GameObject[] weapons;
    public int startWeapon = 0;

    private int actualWeapon = -1;
    private GameObject[] instantiatedWeapons;
    
    private Weapon currentWeapon;
    
    public Transform playerCamera;
    
    public UIManager uiManager;
    
    private void Start()
    {
        if (FPS_InputManager.Instance != null)
        {
            FPS_InputManager.Instance.ChangeWeapon += ChangeWeapon;
            FPS_InputManager.Instance.SelectWeapon += EquipWeapon;

            FPS_InputManager.Instance.Shoot += ShootCurrentWeapon;
            FPS_InputManager.Instance.Reload += ReloadCurrentWeapon;
        }
        
        instantiatedWeapons = new GameObject[weapons.Length];

        for (int i = 0; i < weapons.Length; i++)
        {
            instantiatedWeapons[i] = Instantiate(weapons[i], weaponHolder);
            Weapon weapon = instantiatedWeapons[i].GetComponent<Weapon>();
            weapon.uiManager = uiManager;
            instantiatedWeapons[i].SetActive(false);
        }
        
        EquipWeapon(startWeapon);
    }

    private void OnDestroy()
    {
        if (FPS_InputManager.Instance != null)
        {
            FPS_InputManager.Instance.ChangeWeapon -= ChangeWeapon;
            FPS_InputManager.Instance.SelectWeapon -= EquipWeapon;

            FPS_InputManager.Instance.Shoot -= ShootCurrentWeapon;
            FPS_InputManager.Instance.Reload -= ReloadCurrentWeapon;
        }
    }

    public void ChangeWeapon(int direction)
    {
        if (weapons == null || weapons.Length <= 1)
            return;

        int next = actualWeapon + direction;
        
        if (next >= weapons.Length)
            next = 0;
        
        if (next < 0)
            next = weapons.Length - 1;

        EquipWeapon(next);
    }

    public void EquipWeapon(int index)
    {
        if (instantiatedWeapons == null || instantiatedWeapons.Length == 0)
            return;

        if (index < 0 || index >= instantiatedWeapons.Length)
            return;

        if (index == actualWeapon)
            return;
        
        if (actualWeapon != -1)
        {
            instantiatedWeapons[actualWeapon].SetActive(false);
        }
        
        instantiatedWeapons[index].SetActive(true);
        
        currentWeapon = instantiatedWeapons[index].GetComponent<Weapon>();
        
        currentWeapon.playerCamera = playerCamera;  
        
        currentWeapon.uiManager.UpdateAmmo(currentWeapon.currentAmmo, currentWeapon.reserveAmmo);
        
        actualWeapon = index;
    }
    
    private void ShootCurrentWeapon()
    {
        if (currentWeapon != null)
        {
            if (currentWeapon.fireMode != Weapon.FireMode.Auto)
            {
                currentWeapon.Shoot();
            }
        }
    }
    
    private void ReloadCurrentWeapon()
    {
        if (currentWeapon != null)
        {
            currentWeapon.Reload();
        }
    }
    
    public bool AddAmmo()
    {
        if (currentWeapon != null)
        {
            return currentWeapon.AddAmmoFromPickup();
        }

        return false;
    }
}
