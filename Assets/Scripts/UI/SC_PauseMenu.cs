
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SC_PauseMenu : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelSettings;

    [Header("Input System")]
    [SerializeField] private InputActionReference accionPausa;

    [Header("Escenas")]
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";

    public static bool EstaPausado { get; private set; } = false;

    private void OnEnable()
    {
        if (accionPausa != null)
        {
            accionPausa.action.performed += AlPulsarPausa;
            accionPausa.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (accionPausa != null)
        {
            accionPausa.action.performed -= AlPulsarPausa;
        }
    }

    public void ActivarInputPausa()
    {
        if (accionPausa != null)
        {
            accionPausa.action.Enable();
        }
    }

    private void AlPulsarPausa(InputAction.CallbackContext context)
    {
        TogglePausa();
    }

    private bool ComprobarPaneles()
    {
        if (panelPausa == null || panelSettings == null)
        {
            Debug.LogError(
                "Los paneles de pausa o settings no estan asignados."
            );

            return false;
        }

        return true;
    }

    public void TogglePausa()
    {
        // No permitir pausar desde MainMenu
        if (SceneManager.GetActiveScene().name == escenaMenuPrincipal)
        {
            return;
        }

        if (!ComprobarPaneles()) return;

        if (panelSettings.activeSelf)
        {
            CerrarSettings();
        }
        else if (EstaPausado)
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
        if (SceneManager.GetActiveScene().name == escenaMenuPrincipal)
            return;

        if (!ComprobarPaneles()) return;

        EstaPausado = true;

        Time.timeScale = 0f;

        panelPausa.SetActive(true);
        panelSettings.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reanudar()
    {
        ResetearPausa();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ResetearPausa()
    {
        EstaPausado = false;

        Time.timeScale = 1f;

        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }

        if (panelSettings != null)
        {
            panelSettings.SetActive(false);
        }
    }

    public void AbrirSettings()
    {
        if (!ComprobarPaneles()) return;
        if (!EstaPausado) return;

        panelPausa.SetActive(false);
        panelSettings.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CerrarSettings()
    {
        if (!ComprobarPaneles()) return;
        if (!EstaPausado) return;

        panelSettings.SetActive(false);
        panelPausa.SetActive(true);

        PlayerPrefs.Save();
    }

    public void Reiniciar()
    {
        ResetearPausa();

        PlayerPrefs.Save();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        ResetearPausa();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerPrefs.Save();

        SceneManager.LoadScene(escenaMenuPrincipal);
    }

    public void SalirDelJuego()
    {
        if (SC_ConfirmationMenu.Instance != null)
        {
            SC_ConfirmationMenu.Instance.AbrirConfirmacion();
        }
    }
}
