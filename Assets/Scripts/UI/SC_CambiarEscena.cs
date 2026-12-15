using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_CambiarEscena : MonoBehaviour
{
    public string nombreEscena;

    private void OnMouseDown()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}
