using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public class TutorialManager : MonoBehaviour
{
    // Permisos globales (en true por defecto para no afectar otros niveles)
    public static bool PuedeCorrer { get; private set; } = true;
    public static bool PuedeAgacharse { get; private set; } = true;
    public static bool PuedeAgarrar { get; private set; } = true;
    public static bool PuedeSaltar { get; private set; } = true;
    public static bool JugadorCongelado { get; private set; } = false;

    private enum PruebaActual
    {
        Ninguna,
        Movimiento,
        Correr,
        Agacharse,
        EsperandoZona,
        Agarrar,
        Saltar
    }

    [Header("Referencias")]
    [SerializeField] private PlayableDirector director;
    [SerializeField] private GameObject hudObjeto;

    [Header("Bloqueo Progresivo y Zona Final")]
    [SerializeField] private bool bloquearHabilidadesAlInicio = true;
    [SerializeField] private bool congelarEnZonaFinal = true;
    [SerializeField] private int numeroZonaFinal = 3; // Trigger donde salen los avisos de Tragos y Minimapa

    [Header("Módulos del HUD (Revelado Progresivo)")]
    [SerializeField] private bool ocultarModulosAlInicio = true;
    [SerializeField] private GameObject hudStamina;
    [SerializeField] private GameObject hudAgarre;
    [SerializeField] private GameObject hudMinimapa;
    [SerializeField] private GameObject hudContadorTragos;
    [SerializeField] private float duracionFadeHUD = 0.45f;

    [Header("Configuración de Parpadeo HUD")]
    [SerializeField] private float duracionParpadeo = 2.5f;
    [SerializeField] private float velocidadParpadeo = 8f;

    [Header("Teclas del Tutorial")]
    [SerializeField] private KeyCode teclaCorrer = KeyCode.LeftShift;
    [SerializeField] private KeyCode teclaAgacharse = KeyCode.C;
    [SerializeField] private KeyCode teclaSaltar = KeyCode.Space;

    [Header("Tiempos y Metas Requeridas")]
    [SerializeField] private float tiempoMovimiento = 2.5f;
    [SerializeField] private float tiempoCorrer = 2.5f;
    [SerializeField] private float tiempoAgacharse = 2.0f;
    [SerializeField] private float tiempoAgarrar = 1.0f;
    [SerializeField] private bool exigirObjetoAgarrado = true;
    [SerializeField] private int saltosRequeridos = 1;

    private PruebaActual pruebaActiva = PruebaActual.Ninguna;
    private float tiempoAcumulado = 0f;
    private int saltosAcumulados = 0;
    private int zonaObjetivoActual = 0;

    private void Awake()
    {
        JugadorCongelado = false;

        if (director == null)
        {
            director = GetComponent<PlayableDirector>();
        }

        if (bloquearHabilidadesAlInicio)
        {
            PuedeCorrer = false;
            PuedeAgacharse = false;
            PuedeAgarrar = false;
            PuedeSaltar = false;
        }

        if (ocultarModulosAlInicio)
        {
            if (hudObjeto != null)
            {
                hudObjeto.SetActive(true);
                CanvasGroup cgPadre = hudObjeto.GetComponent<CanvasGroup>();
                if (cgPadre != null) cgPadre.alpha = 1f;
            }

            OcultarModulo(hudStamina);
            OcultarModulo(hudAgarre);
            OcultarModulo(hudMinimapa);
            OcultarModulo(hudContadorTragos);
        }
    }

    private void OnDestroy()
    {
        JugadorCongelado = false;
        PuedeCorrer = true;
        PuedeAgacharse = true;
        PuedeAgarrar = true;
        PuedeSaltar = true;
    }

    private void Update()
    {
        if (pruebaActiva == PruebaActual.Ninguna || CinematicaIntroNivel.EnCinematica) return;

        bool presionaWASD = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                            Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

        switch (pruebaActiva)
        {
            case PruebaActual.Movimiento:
                if (presionaWASD)
                {
                    AcumularYVerificar(tiempoMovimiento);
                }
                break;

            case PruebaActual.Correr:
                if (presionaWASD && Input.GetKey(teclaCorrer))
                {
                    AcumularYVerificar(tiempoCorrer);
                }
                break;

            case PruebaActual.Agacharse:
                if (Input.GetKey(teclaAgacharse))
                {
                    AcumularYVerificar(tiempoAgacharse);
                }
                break;

            case PruebaActual.Agarrar:
                bool estaAgarrando = exigirObjetoAgarrado
                    ? (Input.GetMouseButton(1) && FindFirstObjectByType<FixedJoint>() != null)
                    : Input.GetMouseButton(1);

                if (estaAgarrando)
                {
                    AcumularYVerificar(tiempoAgarrar);
                }
                break;

            case PruebaActual.Saltar:
                if (Input.GetKeyDown(teclaSaltar))
                {
                    saltosAcumulados++;
                    if (saltosAcumulados >= saltosRequeridos)
                    {
                        CompletarPruebaActual();
                    }
                }
                break;
        }
    }

    private void AcumularYVerificar(float meta)
    {
        tiempoAcumulado += Time.deltaTime;

        if (tiempoAcumulado >= meta)
        {
            CompletarPruebaActual();
        }
    }

    private void CompletarPruebaActual()
    {
        pruebaActiva = PruebaActual.Ninguna;
        director.Play();
    }

    // --- MÉTODOS DE PRUEBAS PARA SIGNALS ---

    public void IniciarPruebaMovimiento() => IniciarPrueba(PruebaActual.Movimiento);

    public void IniciarPruebaCorrer()
    {
        PuedeCorrer = true;
        IniciarPrueba(PruebaActual.Correr);
    }

    public void IniciarPruebaAgacharse()
    {
        PuedeAgacharse = true;
        IniciarPrueba(PruebaActual.Agacharse);
    }

    public void IniciarPruebaAgarrar()
    {
        PuedeAgarrar = true;
        IniciarPrueba(PruebaActual.Agarrar);
    }

    public void IniciarPruebaSaltar()
    {
        PuedeSaltar = true;
        saltosAcumulados = 0;
        IniciarPrueba(PruebaActual.Saltar);
    }

    public void DesbloquearTodasLasHabilidades()
    {
        PuedeCorrer = true;
        PuedeAgacharse = true;
        PuedeAgarrar = true;
        PuedeSaltar = true;
    }

    public void DesbloquearJugador()
    {
        JugadorCongelado = false;
        DesbloquearTodasLasHabilidades();
    }

    public void ActivarEnemigos()
    {
        PacoAI[] pacos = FindObjectsByType<PacoAI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (PacoAI paco in pacos)
        {
            NavMeshAgent agente = paco.GetComponent<NavMeshAgent>();
            if (agente != null) agente.enabled = true;
            paco.enabled = true;
        }
    }

    public void IniciarEsperaZona()
    {
        zonaObjetivoActual++;
        IniciarPrueba(PruebaActual.EsperandoZona);
    }

    public void NotificarZonaAlcanzada(int numeroZona)
    {
        if (pruebaActiva == PruebaActual.EsperandoZona && numeroZona == zonaObjetivoActual)
        {
            if (congelarEnZonaFinal && numeroZona == numeroZonaFinal)
            {
                JugadorCongelado = true;
            }
            CompletarPruebaActual();
        }
    }

    private void IniciarPrueba(PruebaActual nuevaPrueba)
    {
        tiempoAcumulado = 0f;
        pruebaActiva = nuevaPrueba;
        director.Pause();
    }

    // --- MÉTODOS DE REVELADO PROGRESIVO DEL HUD ---

    public void RevelarStamina()
    {
        StartCoroutine(MostrarModuloConFade(hudStamina));
    }

    public void RevelarAgarre()
    {
        // Corregido: ahora aparece con fade limpio sin parpadear
        StartCoroutine(MostrarModuloConFade(hudAgarre));
    }

    public void RevelarTragosConParpadeo()
    {
        StartCoroutine(MostrarModuloConParpadeo(hudContadorTragos));
    }

    public void RevelarMinimapaConParpadeo()
    {
        StartCoroutine(MostrarModuloConParpadeo(hudMinimapa));
    }

    public void RevelarMapaYTragos()
    {
        RevelarTragosConParpadeo();
        RevelarMinimapaConParpadeo();
    }

    public void ActivarHUD()
    {
        StartCoroutine(MostrarModuloConFade(hudStamina));
        StartCoroutine(MostrarModuloConFade(hudAgarre));
        StartCoroutine(MostrarModuloConFade(hudMinimapa));
        StartCoroutine(MostrarModuloConFade(hudContadorTragos));
    }

    private void OcultarModulo(GameObject modulo)
    {
        if (modulo == null) return;

        CanvasGroup cg = modulo.GetComponent<CanvasGroup>();
        if (cg == null) cg = modulo.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        modulo.SetActive(false);
    }

    private IEnumerator MostrarModuloConFade(GameObject modulo)
    {
        if (modulo == null) yield break;

        if (hudObjeto != null && !hudObjeto.activeSelf)
        {
            hudObjeto.SetActive(true);
        }

        CanvasGroup cg = modulo.GetComponent<CanvasGroup>();
        if (cg == null) cg = modulo.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        modulo.SetActive(true);

        float tiempo = 0f;
        while (tiempo < duracionFadeHUD)
        {
            tiempo += Time.deltaTime;
            cg.alpha = Mathf.Clamp01(tiempo / duracionFadeHUD);
            yield return null;
        }

        cg.alpha = 1f;
    }

    private IEnumerator MostrarModuloConParpadeo(GameObject modulo)
    {
        if (modulo == null) yield break;

        if (hudObjeto != null && !hudObjeto.activeSelf)
        {
            hudObjeto.SetActive(true);
        }

        CanvasGroup cg = modulo.GetComponent<CanvasGroup>();
        if (cg == null) cg = modulo.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        modulo.SetActive(true);

        float tiempo = 0f;
        while (tiempo < duracionParpadeo)
        {
            tiempo += Time.deltaTime;
            float pulso = Mathf.PingPong(tiempo * velocidadParpadeo, 1f);
            cg.alpha = Mathf.Lerp(0.15f, 1f, pulso);
            yield return null;
        }

        cg.alpha = 1f;
    }
}