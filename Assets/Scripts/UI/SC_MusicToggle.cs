
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class SC_MusicToggle : MonoBehaviour
{
    private Toggle musicToggle;

    private void Awake()
    {
        musicToggle = GetComponent<Toggle>();
    }

    private void OnEnable()
    {
        musicToggle.onValueChanged.AddListener(ToggleMusic);
        ActualizarToggle();
    }

    private void Start()
    {
        ActualizarToggle();
    }

    private void OnDisable()
    {
        musicToggle.onValueChanged.RemoveListener(ToggleMusic);
    }

    private void ActualizarToggle()
    {
        if (SC_GameManager.Instance == null) return;

        AudioSource musicSource =
            SC_GameManager.Instance.MusicSource;

        if (musicSource != null)
        {
            musicToggle.SetIsOnWithoutNotify(musicSource.mute);
        }
    }

    public void ToggleMusic(bool silenciado)
    {
        if (SC_GameManager.Instance == null)
        {
            Debug.LogError("GameManager no encontrado");
            return;
        }

        AudioSource musicSource =
            SC_GameManager.Instance.MusicSource;

        if (musicSource == null)
        {
            Debug.LogError("AudioSource no asignado");
            return;
        }

        musicSource.mute = silenciado;

        Debug.Log("AudioSource: " + musicSource.gameObject.name);
        Debug.Log("Musica silenciada: " + musicSource.mute);
    }
}
