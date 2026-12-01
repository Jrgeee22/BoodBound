
using UnityEngine;
using UnityEngine.UI;

public class SC_MusicToggle : MonoBehaviour
{
    public AudioSource musicSource;
    public Image buttonIcon;
    public Sprite musicOn;
    public Sprite musicOff;

    void Start()
    {
        UpdateIcon();
    }

    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
        UpdateIcon();
        Debug.Log("Musica silenciada: " + musicSource.mute);

    }

    void UpdateIcon()
    {
        buttonIcon.sprite = musicSource.mute
            ? musicOff : musicOn;
    }
}
