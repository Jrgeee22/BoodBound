using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ResetearBarraPrincipal : MonoBehaviour
{
    public SacarSangre sacarSangre;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(LimpiarProgreso);
    }
    void OnDestroy()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(LimpiarProgreso);
        }
    }
    public void LimpiarProgreso()
    {
        SacarSangre objetivo = sacarSangre != null ? sacarSangre : SacarSangre.InstanciaActiva;

        if (objetivo == null)
        {
            Debug.LogWarning("ResetearBarraPrincipal: no hay ninguna instancia activa de SacarSangre.");
            return;
        }

        objetivo.ResetearProgresoPrincipal();
    }
}
