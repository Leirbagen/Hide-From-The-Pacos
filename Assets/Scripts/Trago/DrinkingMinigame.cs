using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DrinkingMinigame : MonoBehaviour
{
    [Header("Elementos de Interfaz (UI)")]
    public GameObject promptText;
    public TextMeshProUGUI qteText;
    public Image pantallaFlash;

    [Header("Configuración del Minijuego")]
    public int longitudSecuencia = 3;
    public float tiempoPorLetra = 2f;
    public GameObject tragoPrefab;
    public Transform puntoDeSpawnTrago;

    [Header("Efectos Visuales (Pantalla)")]
    public Color colorExito = new Color(0f, 1f, 0f, 0.4f);
    public Color colorFallo = new Color(1f, 0f, 0f, 0.4f);
    public float duracionFlash = 0.5f;

    [Header("Efectos de Letras (Dinamismo)")]
    public float radioMovimiento = 100f;
    public float multiplicadorEscala = 1.8f;
    public float suavidadEscala = 15f;

    [Header("Aviso Tutorial (Opcional - Dejar vacío en otros niveles)")]
    [SerializeField] private CanvasGroup mensajeEntregaTutorial;
    [SerializeField] private float duracionMensajeVisible = 4.5f;
    [SerializeField] private float duracionFadeMensaje = 0.45f;

    private bool jugadorEnZona = false;
    private bool minijuegoActivo = false;
    private bool avisoEntregaMostrado = false;
    private int indiceSecuenciaActual = 0;
    private float temporizadorLetra = 0f;
    private KeyCode teclaActualRequerida;

    private float temporizadorFlash = 0f;
    private Color colorFlashActual;
    private Vector2 posicionOriginalLetra;

    private KeyCode[] teclasPosibles = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.Q, KeyCode.R, KeyCode.F };

    void Start()
    {
        promptText.SetActive(false);
        qteText.gameObject.SetActive(false);
        pantallaFlash.gameObject.SetActive(false);

        if (mensajeEntregaTutorial != null)
        {
            mensajeEntregaTutorial.alpha = 0f;
            mensajeEntregaTutorial.gameObject.SetActive(false);
        }

        posicionOriginalLetra = qteText.rectTransform.anchoredPosition;
    }

    void Update()
    {
        if (CinematicaIntroNivel.EnCinematica || TutorialManager.JugadorCongelado) return;

        if (jugadorEnZona && !minijuegoActivo && Input.GetKeyDown(KeyCode.E))
        {
            IniciarMinijuego();
            return;
        }

        if (minijuegoActivo)
        {
            ManejarQTE();
        }

        if (temporizadorFlash > 0)
        {
            temporizadorFlash -= Time.deltaTime;

            float alpha = (temporizadorFlash / duracionFlash) * colorFlashActual.a;
            Color c = pantallaFlash.color;
            c.a = alpha;
            pantallaFlash.color = c;

            if (temporizadorFlash <= 0)
            {
                pantallaFlash.gameObject.SetActive(false);
            }
        }

        if (qteText.gameObject.activeSelf)
        {
            qteText.transform.localScale = Vector3.Lerp(qteText.transform.localScale, Vector3.one, Time.deltaTime * suavidadEscala);
        }
    }

    void IniciarMinijuego()
    {
        minijuegoActivo = true;
        promptText.SetActive(false);
        indiceSecuenciaActual = 0;

        temporizadorFlash = 0f;
        pantallaFlash.gameObject.SetActive(false);

        SiguienteLetra();
    }

    void SiguienteLetra()
    {
        if (indiceSecuenciaActual >= longitudSecuencia)
        {
            GanarMinijuego();
            return;
        }

        teclaActualRequerida = teclasPosibles[Random.Range(0, teclasPosibles.Length)];
        qteText.text = teclaActualRequerida.ToString();
        qteText.gameObject.SetActive(true);

        Vector2 desplazamientoAleatorio = Random.insideUnitCircle * radioMovimiento;
        qteText.rectTransform.anchoredPosition = posicionOriginalLetra + desplazamientoAleatorio;

        qteText.transform.localScale = Vector3.one * multiplicadorEscala;

        Color c = qteText.color;
        c.a = 1f;
        qteText.color = c;

        temporizadorLetra = tiempoPorLetra;
    }

    void ManejarQTE()
    {
        temporizadorLetra -= Time.deltaTime;
        float alpha = temporizadorLetra / tiempoPorLetra;

        Color c = qteText.color;
        c.a = alpha;
        qteText.color = c;

        if (temporizadorLetra <= 0)
        {
            PerderMinijuego();
            return;
        }

        if (Input.anyKeyDown)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) return;

            if (Input.GetKeyDown(teclaActualRequerida))
            {
                MostrarFlash(colorExito);
                indiceSecuenciaActual++;
                SiguienteLetra();
            }
            else
            {
                PerderMinijuego();
            }
        }
    }

    void GanarMinijuego()
    {
        minijuegoActivo = false;
        qteText.gameObject.SetActive(false);

        Instantiate(tragoPrefab, puntoDeSpawnTrago.position, Quaternion.identity);

        if (!avisoEntregaMostrado && mensajeEntregaTutorial != null)
        {
            avisoEntregaMostrado = true;
            StartCoroutine(MostrarAvisoEntrega());
        }
    }

    private IEnumerator MostrarAvisoEntrega()
    {
        mensajeEntregaTutorial.alpha = 0f;
        mensajeEntregaTutorial.gameObject.SetActive(true);

        // Fade In
        float tiempo = 0f;
        while (tiempo < duracionFadeMensaje)
        {
            tiempo += Time.deltaTime;
            mensajeEntregaTutorial.alpha = Mathf.Clamp01(tiempo / duracionFadeMensaje);
            yield return null;
        }
        mensajeEntregaTutorial.alpha = 1f;

        // Tiempo en pantalla
        yield return new WaitForSeconds(duracionMensajeVisible);

        // Fade Out
        tiempo = 0f;
        while (tiempo < duracionFadeMensaje)
        {
            tiempo += Time.deltaTime;
            mensajeEntregaTutorial.alpha = 1f - Mathf.Clamp01(tiempo / duracionFadeMensaje);
            yield return null;
        }

        mensajeEntregaTutorial.alpha = 0f;
        mensajeEntregaTutorial.gameObject.SetActive(false);
    }

    void PerderMinijuego()
    {
        minijuegoActivo = false;
        qteText.gameObject.SetActive(false);

        MostrarFlash(colorFallo);

        Invoke("ReiniciarPrompt", 1.5f);
    }

    void MostrarFlash(Color color)
    {
        colorFlashActual = color;
        pantallaFlash.color = colorFlashActual;
        pantallaFlash.gameObject.SetActive(true);
        temporizadorFlash = duracionFlash;
    }

    void ReiniciarPrompt()
    {
        if (jugadorEnZona) promptText.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.GetComponent<PlayerController>() != null)
        {
            jugadorEnZona = true;
            if (!minijuegoActivo) promptText.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.root.GetComponent<PlayerController>() != null)
        {
            jugadorEnZona = false;
            promptText.SetActive(false);
            if (minijuegoActivo) PerderMinijuego();
        }
    }
}