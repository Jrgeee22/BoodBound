using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class SacarSangre : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Image fillImage;
    public Image lifeBarImage;
    public TextMeshProUGUI uiText;
    
    public GameObject npcTarget;
    
    public GameObject siguienteNpcEnEscena;
    
    public Transform puntoAparicion;
    
    public float vidaInicialSiguienteNpc = 1f;

    public float delayBeforeFill = 1.0f;
    public float fillDuration = 1.5f;
    
    public float consumoVidaPorCiclo = 1f / 3f;
    
    public float velocidadBajadaVida = 0.5f;

    public string[] randomTexts;

    private static bool hasSavedState = false;
    private static float savedFillAmount = 0f;
    private static float savedLifeFillAmount = 1f;
    private static float savedTargetLifeFillAmount = 1f;
    private static bool savedNpcDestroyed = false;

    private bool isHolding = false;
    private bool isCompleted = false;
    private bool isLifeDepleted = false;
    private bool npcDestroyed = false;
    private float currentDelayTimer = 0f;
    private float targetLifeFillAmount = 1f;

    public float esconderDelay = 2.0f;
    private Coroutine esconder;
    
    public static SacarSangre InstanciaActiva { get; private set; }

    void Start()
    {
        InstanciaActiva = this;
        if (npcTarget == null)
        {
            npcTarget = gameObject;
        }

        if (!hasSavedState)
        {
            savedFillAmount = fillImage != null ? fillImage.fillAmount : 0f;
            savedLifeFillAmount = lifeBarImage != null ? lifeBarImage.fillAmount : 1f;
            savedTargetLifeFillAmount = savedLifeFillAmount;
            savedNpcDestroyed = false;
            hasSavedState = true;
        }

        AplicarEstadoGuardado();
    }
    private void AplicarEstadoGuardado()
    {
        npcDestroyed = savedNpcDestroyed;

        if (npcDestroyed)
        {
            isLifeDepleted = true;
            DestruirNpcSiCorresponde();
            return;
        }

        if (fillImage != null)
        {
            fillImage.fillAmount = Mathf.Clamp01(savedFillAmount);
            isCompleted = fillImage.fillAmount >= 1f;
        }

        targetLifeFillAmount = Mathf.Clamp01(savedTargetLifeFillAmount);

        if (lifeBarImage != null)
        {
            lifeBarImage.fillAmount = Mathf.Clamp01(savedLifeFillAmount);
            isLifeDepleted = lifeBarImage.fillAmount <= 0f && targetLifeFillAmount <= 0f;

            if (isLifeDepleted)
            {
                ManejarVidaAgotada();
            }
        }
    }
    private void GuardarEstado()
    {
        if (fillImage != null)
            savedFillAmount = fillImage.fillAmount;

        if (lifeBarImage != null)
            savedLifeFillAmount = lifeBarImage.fillAmount;

        savedTargetLifeFillAmount = targetLifeFillAmount;
        savedNpcDestroyed = npcDestroyed;
    }
    //PRUEBAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA
    public void ResetearProgresoPrincipal()
    {
        if (npcDestroyed) return;

        if (fillImage != null)
        {
            fillImage.fillAmount = 0f;
        }

        isCompleted = false;
        isHolding = false;
        currentDelayTimer = 0f;

        GuardarEstado();
    }
    //PRUEBAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA
    void Update()
    {
        if (npcDestroyed) return;

        ActualizarBajadaProgresivaDeVida();

        if (fillImage == null || isCompleted || isLifeDepleted) return;

        if (isHolding)
        {
            if (currentDelayTimer < delayBeforeFill)
            {
                currentDelayTimer += Time.deltaTime;
            }
            else
            {
                float deltaFill = Time.deltaTime / fillDuration;
                fillImage.fillAmount = Mathf.Min(1f, fillImage.fillAmount + deltaFill);

                targetLifeFillAmount = Mathf.Max(0f, targetLifeFillAmount - (deltaFill * consumoVidaPorCiclo));

                if (fillImage.fillAmount >= 1f)
                {
                    fillImage.fillAmount = 1f;
                    isCompleted = true;
                    isHolding = false;
                }

                GuardarEstado();
            }
        }
        else
        {
            currentDelayTimer = 0f;
        }
    }
    private void ActualizarBajadaProgresivaDeVida()
    {
        if (lifeBarImage == null) return;

        if (!Mathf.Approximately(lifeBarImage.fillAmount, targetLifeFillAmount))
        {
            lifeBarImage.fillAmount = Mathf.MoveTowards(
                lifeBarImage.fillAmount,
                targetLifeFillAmount,
                velocidadBajadaVida * Time.deltaTime
            );

            if (lifeBarImage.fillAmount <= 0f && targetLifeFillAmount <= 0f)
            {
                lifeBarImage.fillAmount = 0f;
                ManejarVidaAgotada();
            }

            GuardarEstado();
        }
    }
    private void ManejarVidaAgotada()
    {
        isLifeDepleted = true;
        isHolding = false;
        currentDelayTimer = 0f;

        if (fillImage != null)
        {
            fillImage.fillAmount = 0f;
            isCompleted = false;
        }

        DestruirNpcSiCorresponde();
    }
    private void DestruirNpcSiCorresponde()
    {
        if (npcDestroyed) return;

        npcDestroyed = true;

        Vector3 spawnPos = puntoAparicion != null 
            ? puntoAparicion.position 
            : (npcTarget != null ? npcTarget.transform.position : Vector3.zero);

        Quaternion spawnRot = puntoAparicion != null
            ? puntoAparicion.rotation
            : (npcTarget != null ? npcTarget.transform.rotation : Quaternion.identity);

        if (npcTarget != null)
        {
            Destroy(npcTarget);
        }

        if (siguienteNpcEnEscena != null)
        {
            if (puntoAparicion != null)
            {
                siguienteNpcEnEscena.transform.position = spawnPos;
                siguienteNpcEnEscena.transform.rotation = spawnRot;
            }

            siguienteNpcEnEscena.SetActive(true);
            npcTarget = siguienteNpcEnEscena;
            siguienteNpcEnEscena = null;
            
            float vidaInicial = Mathf.Clamp01(vidaInicialSiguienteNpc);
            npcDestroyed = false;
            isLifeDepleted = vidaInicial <= 0f;
            isCompleted = false;
            isHolding = false;
            currentDelayTimer = 0f;
            targetLifeFillAmount = vidaInicial;

            if (fillImage != null)
                fillImage.fillAmount = 0f;

            if (lifeBarImage != null)
                lifeBarImage.fillAmount = vidaInicial;

            GuardarEstado();
        }
        else
        {
            savedNpcDestroyed = true;
            GuardarEstado();
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isCompleted && !isLifeDepleted && !npcDestroyed)
        {
            isHolding = true;
            currentDelayTimer = 0f;
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
    public void Onclick()
    {
        if (npcDestroyed) return;

        if (randomTexts != null && randomTexts.Length > 0)
        {
            int randomIndex = Random.Range(0, randomTexts.Length);
            string textoElegido = randomTexts[randomIndex];
            if (uiText != null)
            {
                uiText.text = textoElegido;
                uiText.gameObject.SetActive(true);

                if (esconder != null)
                    StopCoroutine(esconder);

                esconder = StartCoroutine(EsconderTextAfterDelay(esconderDelay));
            }
        }
    }
    private IEnumerator EsconderTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        uiText.gameObject.SetActive(false);
        esconder = null;
    }
}