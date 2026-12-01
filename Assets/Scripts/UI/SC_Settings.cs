
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SC_Settings : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelSettings;

    [Header("Musica")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private TMP_Text volumeText;

    private void Start()
    {
        float volumen = PlayerPrefs.GetFloat("MusicVolume", 1f);

        musicSlider.SetValueWithoutNotify(volumen);

        musicSlider.onValueChanged.AddListener(CambiarVolumen);

        CambiarVolumen(volumen);
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(CambiarVolumen);
        }
    }

    public void AbrirSettings()
    {
        panelPrincipal.SetActive(false);
        panelSettings.SetActive(true);
    }

    public void CerrarSettings()
    {
        panelSettings.SetActive(false);
        panelPrincipal.SetActive(true);

        PlayerPrefs.Save();
    }

    public void CambiarVolumen(float volumen)
    {
        if (musicSource != null)
        {
            musicSource.volume = volumen;
        }

        if (volumeText != null)
        {
            volumeText.text = Mathf.RoundToInt(volumen * 100f) + "%";
        }
        else
        {
            Debug.LogWarning("Volume Text no asignado");
        }

        PlayerPrefs.SetFloat("MusicVolume", volumen);

        Debug.Log("Volumen: " + volumen);
    }
}
