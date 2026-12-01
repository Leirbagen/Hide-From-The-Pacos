using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EstadisticasNivelManager : MonoBehaviour
{
    public static EstadisticasNivelManager Instance { get; private set; }

    [Header("Configuración del Nivel (Editable por escena)")]
    [SerializeField] private int xpFijaPorGanar = 150;
    [SerializeField] private int recompensaBaseBs = 50;
    [SerializeField] private int bonoPorPacoDistraido = 10;
    [SerializeField] private int penalizacionPorDeteccion = 5;
    [SerializeField] private int recompensaMinimaBs = 15;
    [SerializeField] private int recompensaMaximaBs = 150;

    [Header("Panel Victoria y Textos de Estadísticas")]
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private TextMeshProUGUI txtVecesDetectado;
    [SerializeField] private TextMeshProUGUI txtPacosDistraidos;
    [SerializeField] private TextMeshProUGUI txtRecompensaBs;

    [Header("Colores de Rendimiento")]
    [SerializeField] private int umbralDeteccionesMalo = 6;
    [SerializeField] private Color colorNormal = Color.white;
    [SerializeField] private Color colorAlerta = new Color(0.95f, 0.2f, 0.2f);
    [SerializeField] private Color colorDestacado = new Color(1f, 0.9f, 0.1f);
    [SerializeField] private Color colorDinero = new Color(0.2f, 0.9f, 0.35f);

    [Header("UI de Nivel y Experiencia")]
    [SerializeField] private TextMeshProUGUI txtNivelActual;
    [SerializeField] private TextMeshProUGUI txtXpGanada;
    [SerializeField] private Slider barraExperiencia;
    [SerializeField] private float duracionAnimacionXP = 1.5f;

    [Header("Navegación")]
    [SerializeField] private string nombreEscenaMenu = "MenuInicial";
    [SerializeField] private bool esNivelTutorial = false;
    [SerializeField] private bool esNivel1 = false;

    private int vecesDetectado = 0;
    private int pacosDistraidos = 0;
    private bool nivelFinalizado = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RegistrarDeteccion()
    {
        if (nivelFinalizado)
        {
            return;
        }
        vecesDetectado++;
    }

    public void RegistrarPacoDistraido()
    {
        if (nivelFinalizado)
        {
            return;
        }
        pacosDistraidos++;
    }

    public void CompletarNivelConVictoria()
    {
        if (nivelFinalizado)
        {
            return;
        }
        nivelFinalizado = true;

        if (esNivelTutorial)
        {
            ProgresoJugador.CompletarTutorial();
        }

        if (esNivel1)
        {
            ProgresoJugador.CompletarNivel1();
        }

        int totalBs = recompensaBaseBs
                    + (pacosDistraidos * bonoPorPacoDistraido)
                    - (vecesDetectado * penalizacionPorDeteccion);

        totalBs = Mathf.Clamp(totalBs, recompensaMinimaBs, recompensaMaximaBs);

        if (txtVecesDetectado != null)
        {
            txtVecesDetectado.text = vecesDetectado.ToString();
            txtVecesDetectado.color = vecesDetectado >= umbralDeteccionesMalo ? colorAlerta : colorNormal;
        }

        if (txtPacosDistraidos != null)
        {
            txtPacosDistraidos.text = pacosDistraidos.ToString();
            txtPacosDistraidos.color = pacosDistraidos > 0 ? colorDestacado : colorNormal;
        }

        if (txtRecompensaBs != null)
        {
            txtRecompensaBs.text = $"{totalBs} Bs";
            txtRecompensaBs.color = colorDinero;
        }

        if (txtXpGanada != null)
        {
            txtXpGanada.text = $"+{xpFijaPorGanar} XP";
        }

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ProcesarYAnimarProgreso(totalBs, xpFijaPorGanar);
    }

    private void ProcesarYAnimarProgreso(int bsGanados, int xpGanada)
    {
        int nivelInicial = ProgresoJugador.ObtenerNivel();
        int xpInicial = ProgresoJugador.ObtenerExperiencia();

        ProgresoJugador.AgregarDinero(bsGanados);
        ProgresoJugador.AgregarExperiencia(xpGanada);

        int nivelFinal = ProgresoJugador.ObtenerNivel();
        int xpFinal = ProgresoJugador.ObtenerExperiencia();

        StartCoroutine(AnimarBarraExperiencia(nivelInicial, xpInicial, nivelFinal, xpFinal));
    }

    private IEnumerator AnimarBarraExperiencia(int nivelIni, int xpIni, int nivelFin, int xpFin)
    {
        if (barraExperiencia == null)
        {
            yield break;
        }

        float xpNecesaria = ProgresoJugador.XP_PARA_SUBIR_NIVEL;

        if (txtNivelActual != null)
        {
            txtNivelActual.text = $"NIVEL {nivelIni}";
        }
        barraExperiencia.value = xpIni / xpNecesaria;

        yield return new WaitForSecondsRealtime(0.4f);

        if (nivelFin > nivelIni)
        {
            int nivelesSubidos = nivelFin - nivelIni;
            float tiempoPorTramo = duracionAnimacionXP / (nivelesSubidos + 1);
            float inicio = xpIni / xpNecesaria;

            for (int i = 0; i < nivelesSubidos; i++)
            {
                float t = 0f;
                while (t < tiempoPorTramo)
                {
                    t += Time.unscaledDeltaTime;
                    barraExperiencia.value = Mathf.Lerp(inicio, 1f, t / tiempoPorTramo);
                    yield return null;
                }

                barraExperiencia.value = 0f;
                inicio = 0f;
                if (txtNivelActual != null)
                {
                    txtNivelActual.text = $"NIVEL {nivelIni + i + 1}";
                }
            }

            float tFinal = 0f;
            float destino = xpFin / xpNecesaria;
            while (tFinal < tiempoPorTramo)
            {
                tFinal += Time.unscaledDeltaTime;
                barraExperiencia.value = Mathf.Lerp(0f, destino, tFinal / tiempoPorTramo);
                yield return null;
            }
            barraExperiencia.value = destino;
        }
        else
        {
            float t = 0f;
            float inicio = xpIni / xpNecesaria;
            float destino = xpFin / xpNecesaria;
            while (t < duracionAnimacionXP)
            {
                t += Time.unscaledDeltaTime;
                barraExperiencia.value = Mathf.Lerp(inicio, destino, t / duracionAnimacionXP);
                yield return null;
            }
            barraExperiencia.value = destino;
        }
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}