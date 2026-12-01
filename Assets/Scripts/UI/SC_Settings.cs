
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
        CambiarVolumen(volumen);

        panelSettings.SetActive(false);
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
        musicSource.volume = volumen;

        volumeText.text =
            Mathf.RoundToInt(volumen * 100) + "%";

        PlayerPrefs.SetFloat("MusicVolume", volumen);
    }
}
