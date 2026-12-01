using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SC_PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private InputActionReference accionPausa;
    [SerializeField] private InputActionReference sprint;

    public static bool EstaPausado { get; private set; } = false;

    private void OnEnable()
    {
        if (accionPausa != null)
        {
            accionPausa.action.Enable();
            accionPausa.action.performed += AlPulsarPausa;
        }
    }

    private void OnDisable()
    {
        if (accionPausa != null)
        {
            accionPausa.action.performed -= AlPulsarPausa;
            accionPausa.action.Disable();
        }
    }

    private void AlPulsarPausa(InputAction.CallbackContext context)
    {
        TogglePausa();
    }

    public void TogglePausa()
    {
        if (EstaPausado)
        {
            Reanudar();
        }
        else
        {
            Pausar();
        }
    }

    public void Pausar()
    {
        EstaPausado = true;

        if (panelPausa != null)
        {
            panelPausa.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void Reanudar()
    {
        EstaPausado = false;

        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Time.timeScale = 1f;
    }

    public void SalirDelJuego()
    {
        Time.timeScale = 1f;
        EstaPausado = false;
        //Application.Quit(); 
        SceneManager.LoadScene("MenuPrincipal");
    }
}