
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_MainMenu : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        Debug.Log("Boton Play pulsado");

        Time.timeScale = 1f;

        SceneManager.LoadScene("Claudia_Shooter");
    }

    public void Exit()
    {
        Application.Quit();
    }
}
