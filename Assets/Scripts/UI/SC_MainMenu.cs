using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_MainMenu: MonoBehaviour
{

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void JUGAR()
    {
        SceneManager.LoadScene("Claudia_Shooter");
    }

    public void OPCIONES()
    {

    }

    public void SALIR()
    {
        Application.Quit();
    }

    public void VOLVERMENU()
    {
        SceneManager.LoadScene("Main_Menu");
    }
}
