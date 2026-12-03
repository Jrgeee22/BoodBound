
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1000)]
public class SC_GameManager : MonoBehaviour
{
    public static SC_GameManager Instance { get; private set; }

    [Header("Managers")]
    [SerializeField] private SC_PauseMenu pauseManager;
    [SerializeField] private SC_Settings settingsManager;
    [SerializeField] private AudioSource musicSource;

    [Header("UI")]
    [SerializeField] private GameObject canvasGlobal;

    [Header("Escenas")]
    [SerializeField] private string escenaMenuPrincipal = "MainMenu";

    public SC_PauseMenu PauseManager => pauseManager;
    public SC_Settings SettingsManager => settingsManager;
    public AudioSource MusicSource => musicSource;

    public bool EnMenuPrincipal =>
        SceneManager.GetActiveScene().name == escenaMenuPrincipal;

    private void Awake()
    {
        // Evitar GameManagers duplicados
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded += AlCambiarEscena;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= AlCambiarEscena;
    }

    private void Start()
    {
        ConfigurarEscena(SceneManager.GetActiveScene());
    }

    private void AlCambiarEscena(Scene escena, LoadSceneMode modo)
    {
        ConfigurarEscena(escena);
    }

    private void ConfigurarEscena(Scene escena)
    {
        Time.timeScale = 1f;

        bool esMenuPrincipal =
            escena.name == escenaMenuPrincipal;

        // Resetear el menu de pausa
        if (pauseManager != null)
        {
            pauseManager.ResetearPausa();
        }

        // Mostrar la UI global solamente en el juego
        if (canvasGlobal != null)
        {
            canvasGlobal.SetActive(!esMenuPrincipal);
        }

        // Recuperar el Input de pausa
        if (pauseManager != null)
        {
            pauseManager.ActivarInputPausa();
        }

        // Recuperar el volumen guardado
        if (musicSource != null)
        {
            musicSource.volume =
                PlayerPrefs.GetFloat("MusicVolume", 1f);
        }

        // Configurar el cursor
        Cursor.lockState = esMenuPrincipal
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = esMenuPrincipal;

        Debug.Log("Escena cargada: " + escena.name);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
