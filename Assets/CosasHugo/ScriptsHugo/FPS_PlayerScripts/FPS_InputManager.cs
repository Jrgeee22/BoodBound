using UnityEngine;
using System;

public class FPS_InputManager : MonoBehaviour
{
    public static FPS_InputManager Instance;
    
    private FPSInputActions inputActions;

    public Action Jump;
    
    public Action<int> ChangeWeapon;
    public Action<int> SelectWeapon;
    
    public Action Shoot;
    public Action Reload;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        DontDestroyOnLoad(gameObject);

        inputActions = new FPSInputActions();
        inputActions.Enable();
        
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    public Vector2 GetInputMoveValue()
    {
        return inputActions.Combat.Move.ReadValue<Vector2>();
    }
    
    public Vector2 GetInputLookValue()
    {
        return inputActions.Combat.Look.ReadValue<Vector2>();
    }
    
    private void OnJumpPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Jump?.Invoke();
    }
    
    private void OnChangeWeaponPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        float scroll = context.ReadValue<float>();

        if (scroll > 0)
        {
            ChangeWeapon?.Invoke(1);
        }
        else if (scroll < 0)
        {
            ChangeWeapon?.Invoke(-1);
        }
    }
    
    private void OnWeapon1Performed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        SelectWeapon?.Invoke(0); 
    }
    private void OnWeapon2Performed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        SelectWeapon?.Invoke(1); 
    }
    private void OnWeapon3Performed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        SelectWeapon?.Invoke(2); 
    }
    private void OnWeapon4Performed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        SelectWeapon?.Invoke(3); 
    }
    
    private void OnShootPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Shoot?.Invoke();
    }
    
    private void OnReloadPerformed(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        Reload?.Invoke();
    }
    
    public bool IsShooting()
    {
        return inputActions.Combat.Fire.IsPressed();
    }
    
    public bool IsSprinting()
    {
        return inputActions.Combat.Sprint.IsPressed();
    }
    
    private void OnEnable()
    {
        inputActions.Combat.Jump.performed += OnJumpPerformed;
        
        inputActions.Combat.ChangeWeapon.performed += OnChangeWeaponPerformed;

        inputActions.Combat.Weapon1.performed += OnWeapon1Performed;
        inputActions.Combat.Weapon2.performed += OnWeapon2Performed;
        inputActions.Combat.Weapon3.performed += OnWeapon3Performed;
        inputActions.Combat.Weapon4.performed += OnWeapon4Performed;
        
        inputActions.Combat.Fire.performed += OnShootPerformed;
        inputActions.Combat.Reload.performed += OnReloadPerformed;
    }

    private void OnDisable()
    {
        inputActions.Combat.Jump.performed -= OnJumpPerformed;
        
        inputActions.Combat.ChangeWeapon.performed -= OnChangeWeaponPerformed;

        inputActions.Combat.Weapon1.performed -= OnWeapon1Performed;
        inputActions.Combat.Weapon2.performed -= OnWeapon2Performed;
        inputActions.Combat.Weapon3.performed -= OnWeapon3Performed;
        inputActions.Combat.Weapon4.performed -= OnWeapon4Performed;
        
        inputActions.Combat.Fire.performed -= OnShootPerformed;
        inputActions.Combat.Reload.performed -= OnReloadPerformed;
    }
}
