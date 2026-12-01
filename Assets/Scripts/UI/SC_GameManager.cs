
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_GameManager : MonoBehaviour
{
    public static SC_GameManager Instance { get; private set; }

    [Header("Managers")]
    [SerializeField] private SC_PauseMenu pauseManager;
    [SerializeField] private SC_Settings settingsManager;
    [SerializeField] private AudioSource musicSource;

    [Header("UI")]
    [SerializeField] private GameObject canvasGlobal;

    public SC_PauseMenu PauseManager => pauseManager;
    public SC_Settings SettingsManager => settingsManager;
    public AudioSource MusicSource => musicSource;

    public bool EnMenuPrincipal =>
        SceneManager.GetActiveScene().name == "MainMenu";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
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

    private void AlCambiarEscena(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = 1f;

        bool esMenuPrincipal = escena.name == "MainMenu";

        if (pauseManager != null)
        {
            pauseManager.ResetearPausa();
        }

        if (canvasGlobal != null)
        {
            canvasGlobal.SetActive(!esMenuPrincipal);
        }

        if (musicSource != null)
        {
            musicSource.volume =
                PlayerPrefs.GetFloat("MusicVolume", 1f);
        }

        Cursor.lockState = esMenuPrincipal
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = esMenuPrincipal;
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
