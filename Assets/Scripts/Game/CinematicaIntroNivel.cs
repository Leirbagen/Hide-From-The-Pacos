using System;
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class CinematicaIntroNivel : MonoBehaviour
{
    public static bool EnCinematica { get; private set; }

    [Header("Cámaras de la Intro")]
    [SerializeField] private CinemachineCamera camCementerio;
    [SerializeField] private CinemachineCamera camJugador;

    [Header("Objetivos (Se buscan solos si se dejan vacíos)")]
    [SerializeField] private Transform objetivoCementerio;
    [SerializeField] private Transform objetivoJugador;

    [Header("Tiempos y Curva de Movimiento")]
    [SerializeField] private float duracionTomaCementerio = 3.5f;
    [SerializeField] private float duracionTomaJugador = 3.0f;
    [SerializeField] private AnimationCurve curvaSuavizado = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [SerializeField] private float alturaArco = 0.8f;

    [Header("Offsets relativos al Cementerio")]
    [SerializeField] private Vector3 inicioOffsetCementerio = new Vector3(-4f, 5f, -5f);
    [SerializeField] private Vector3 finOffsetCementerio = new Vector3(2f, 3f, -3f);

    [Header("Offsets relativos al Jugador")]
    [SerializeField] private Vector3 inicioOffsetJugador = new Vector3(3f, 5f, -5f);
    [SerializeField] private Vector3 finOffsetJugador = new Vector3(0f, 2.5f, -2.8f);

    [Header("Textos Cinemáticos (Con CanvasGroup)")]
    [SerializeField] private CanvasGroup textoCementerio;
    [SerializeField] private CanvasGroup textoJugador;
    [SerializeField] private float duracionFadeTexto = 0.45f;

    [Header("Transición y UI Opcional")]
    [SerializeField] private CanvasGroup hudCanvasGroup;
    [SerializeField] private CanvasGroup panelFadeNegro;
    [SerializeField] private float duracionFade = 0.25f;
    [SerializeField] private bool permitirSaltarConEspacio = true;

    private CinemachineBrain brain;
    private CinemachineBlendDefinition blendOriginal;
    private bool blendGuardado;

    private void Awake()
    {
        brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain != null)
        {
            blendOriginal = brain.DefaultBlend;
            blendGuardado = true;
        }

        // Oculta ambos textos desde el frame 0 para evitar parpadeos
        if (textoCementerio != null) textoCementerio.alpha = 0f;
        if (textoJugador != null) textoJugador.alpha = 0f;
        if (hudCanvasGroup != null) hudCanvasGroup.alpha = 0f;

        DetectarObjetivos();

        if (objetivoCementerio != null && camCementerio != null)
        {
            camCementerio.gameObject.SetActive(true);
            camCementerio.Priority = 20;
            camCementerio.Target.TrackingTarget = objetivoCementerio;

            if (camJugador != null)
            {
                camJugador.Priority = 0;
                camJugador.gameObject.SetActive(false);
            }

            Vector3 posInicioCem = objetivoCementerio.position + inicioOffsetCementerio;
            Quaternion rotInicioCem = Quaternion.LookRotation(objetivoCementerio.position - posInicioCem);
            camCementerio.ForceCameraPosition(posInicioCem, rotInicioCem);
        }
    }

    private void Start()
    {
        if (objetivoCementerio != null && objetivoJugador != null)
        {
            StartCoroutine(EjecutarIntro());
        }
        else
        {
            FinalizarIntro();
        }
    }

    private void Update()
    {
        if (EnCinematica && permitirSaltarConEspacio && Input.GetKeyDown(KeyCode.Space))
        {
            StopAllCoroutines();
            FinalizarIntro();
        }
    }

    private void DetectarObjetivos()
    {
        if (objetivoCementerio == null)
        {
            GameObject cem = GameObject.Find("Cementerio de Elefantes");
            if (cem != null) objetivoCementerio = cem.transform;
        }

        if (objetivoJugador == null)
        {
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null) objetivoJugador = player.transform;
        }
    }

    private IEnumerator EjecutarIntro()
    {
        EnCinematica = true;
        if (hudCanvasGroup != null) hudCanvasGroup.alpha = 0f;
        if (panelFadeNegro != null) panelFadeNegro.alpha = 0f;

        // 1. RECORRIDO EN EL CEMENTERIO + FADE IN/OUT DE SU TEXTO
        if (textoCementerio != null)
        {
            yield return new WaitForSeconds(1);
            StartCoroutine(MostrarTextoConFade(textoCementerio, duracionTomaCementerio));
        }

        yield return MoverCamaraSuave(
            camCementerio.transform,
            objetivoCementerio,
            () => inicioOffsetCementerio,
            () => finOffsetCementerio,
            duracionTomaCementerio
        );

        // 2. CORTE INSTANTÁNEO HACIA EL JUGADOR
        if (panelFadeNegro != null)
        {
            yield return AnimarFade(panelFadeNegro, 0f, 1f, duracionFade);
        }

        if (brain != null)
        {
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
        }

        Vector3 posInicioJug = objetivoJugador.position + inicioOffsetJugador;
        Quaternion rotInicioJug = Quaternion.LookRotation(objetivoJugador.position - posInicioJug);

        camJugador.gameObject.SetActive(true);
        camJugador.Target.TrackingTarget = objetivoJugador;
        camJugador.ForceCameraPosition(posInicioJug, rotInicioJug);
        camJugador.Priority = 25;

        camCementerio.Priority = 0;
        camCementerio.gameObject.SetActive(false);

        if (brain != null)
        {
            brain.transform.SetPositionAndRotation(posInicioJug, rotInicioJug);
        }

        yield return new WaitForEndOfFrame();

        if (brain != null && blendGuardado)
        {
            brain.DefaultBlend = blendOriginal;
        }

        if (panelFadeNegro != null)
        {
            yield return AnimarFade(panelFadeNegro, 1f, 0f, duracionFade);
        }

        // 3. RECORRIDO EN EL JUGADOR + FADE IN/OUT DE SU TEXTO
        if (textoJugador != null)
        {
            StartCoroutine(MostrarTextoConFade(textoJugador, duracionTomaJugador));
        }

        yield return MoverCamaraSuave(
            camJugador.transform,
            objetivoJugador,
            () => inicioOffsetJugador,
            () => finOffsetJugador,
            duracionTomaJugador
        );

        // 4. TRANSICIÓN SUAVE HACIA LA CÁMARA NORMAL DE GAMEPLAY
        FinalizarIntro();
    }

    private IEnumerator MostrarTextoConFade(CanvasGroup grupoTexto, float duracionTotalToma)
    {
        float fade = Mathf.Min(duracionFadeTexto, duracionTotalToma * 0.45f);
        float tiempoVisible = Mathf.Max(0f, duracionTotalToma - (fade * 2f));

        yield return AnimarFade(grupoTexto, 0f, 1f, fade);
        yield return new WaitForSeconds(tiempoVisible);
        yield return AnimarFade(grupoTexto, 1f, 0f, fade);
    }

    private IEnumerator MoverCamaraSuave(Transform camTransform, Transform objetivo, Func<Vector3> getInicioOffset, Func<Vector3> getFinOffset, float duracion)
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);
            float tSuave = curvaSuavizado.Evaluate(t);

            Vector3 inicio = objetivo.position + getInicioOffset();
            Vector3 fin = objetivo.position + getFinOffset();

            Vector3 posicionBase = Vector3.Lerp(inicio, fin, tSuave);
            posicionBase.y += Mathf.Sin(t * Mathf.PI) * alturaArco;

            camTransform.position = posicionBase;
            yield return null;
        }

        camTransform.position = objetivo.position + getFinOffset();
    }

    private IEnumerator AnimarFade(CanvasGroup grupo, float inicio, float fin, float duracion)
    {
        if (grupo == null) yield break;

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(inicio, fin, tiempo / duracion);
            yield return null;
        }
        grupo.alpha = fin;
    }

    private void FinalizarIntro()
    {
        EnCinematica = false;

        if (brain != null && blendGuardado)
        {
            brain.DefaultBlend = blendOriginal;
        }

        if (camCementerio != null)
        {
            camCementerio.Priority = 0;
            camCementerio.gameObject.SetActive(false);
        }

        if (camJugador != null)
        {
            camJugador.Priority = 0;
            camJugador.gameObject.SetActive(false);
        }

        if (textoCementerio != null) textoCementerio.alpha = 0f;
        if (textoJugador != null) textoJugador.alpha = 0f;
        if (panelFadeNegro != null) panelFadeNegro.alpha = 0f;
        if (hudCanvasGroup != null) hudCanvasGroup.alpha = 1f;
    }

    private void OnDrawGizmosSelected()
    {
        Transform cem = objetivoCementerio != null ? objetivoCementerio : GameObject.Find("Cementerio de Elefantes")?.transform;
        PlayerController player = FindFirstObjectByType<PlayerController>();
        Transform jug = objetivoJugador != null ? objetivoJugador : (player != null ? player.transform : null);

        if (cem != null)
        {
            DibujarRutaGizmo(cem.position, inicioOffsetCementerio, finOffsetCementerio, Color.cyan);
        }

        if (jug != null)
        {
            DibujarRutaGizmo(jug.position, inicioOffsetJugador, finOffsetJugador, Color.green);
        }
    }

    private void DibujarRutaGizmo(Vector3 centroObjetivo, Vector3 offsetInicio, Vector3 offsetFin, Color color)
    {
        Vector3 inicio = centroObjetivo + offsetInicio;
        Vector3 fin = centroObjetivo + offsetFin;

        Gizmos.color = color;
        Gizmos.DrawWireSphere(inicio, 0.35f);
        Gizmos.DrawSphere(fin, 0.35f);
        Gizmos.DrawLine(inicio, fin);

        Gizmos.color = new Color(color.r, color.g, color.b, 0.35f);
        Gizmos.DrawLine(inicio, centroObjetivo);
        Gizmos.DrawLine(fin, centroObjetivo);
    }
}