
using UnityEngine;

public class SC_ConfirmationMenu : MonoBehaviour
{
    public static SC_ConfirmationMenu Instance { get; private set; }

    [Header("Paneles")]
    [SerializeField] private GameObject panelConfirmation;

    public bool EstaAbierto =>
        panelConfirmation != null &&
        panelConfirmation.activeInHierarchy;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        CancelarSalida();
    }

    public void AbrirConfirmacion()
    {
        if (panelConfirmation == null)
        {
            Debug.LogError("Panel Confirmation no asignado");
            return;
        }

        panelConfirmation.transform.SetAsLastSibling();
        panelConfirmation.SetActive(true);
    }

    public void CancelarSalida()
    {
        if (panelConfirmation != null)
        {
            panelConfirmation.SetActive(false);
        }
    }

    public void ConfirmarSalida()
    {
        PlayerPrefs.Save();

        Time.timeScale = 1f;

        Debug.Log("Saliendo del juego...");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
