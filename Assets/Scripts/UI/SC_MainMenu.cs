
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_MainMenu : MonoBehaviour
{
    [SerializeField] private string escenaJuego = "Claudia_Shooter";

    private void Start()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(escenaJuego);
    }

    public void Exit()
    {
        if (SC_ConfirmationMenu.Instance != null)
        {
            SC_ConfirmationMenu.Instance.AbrirConfirmacion();
        }
        else
        {
            Debug.LogError("Confirmation Manager no encontrado");
        }
    }
}
