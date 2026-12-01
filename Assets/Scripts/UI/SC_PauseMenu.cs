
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

    public static bool EstaPausado { get; private set; } = false;

    private void Start()
    {
        Reanudar();
    }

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
        if (panelSettings.activeSelf)
        {
            CerrarSettings();
            return;
        }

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

        panelPausa.SetActive(true);
        panelSettings.SetActive(false);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Reanudar()
    {
        EstaPausado = false;

        panelPausa.SetActive(false);
        panelSettings.SetActive(false);

        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void AbrirSettings()
    {
        if (!EstaPausado) return;

        panelPausa.SetActive(false);
        panelSettings.SetActive(true);
    }

    public void CerrarSettings()
    {
        panelSettings.SetActive(false);
        panelPausa.SetActive(true);

        PlayerPrefs.Save();
    }

    public void Reiniciar()
    {
        Reanudar();

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        EstaPausado = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        PlayerPrefs.Save();

        SceneManager.LoadScene("MenuPrincipal");
    }
}
