using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PacoAI : MonoBehaviour
{
    public enum Estado { Patrullando, Persiguiendo, Buscando, ArrestoCompletado }
    public Estado estadoActual = Estado.Patrullando;

    [Header("Navegación y Velocidades")]
    public float radioDePatrulla = 15f;
    public float velocidadPatrulla = 1.8f;
    public float velocidadPersecucion = 3.2f;
    public float velocidadBusqueda = 2.5f;
    public float aceleracionNormal = 12f;
    public float aceleracionPersecucion = 60f;
    private NavMeshAgent agente;

    [Header("Tiempos de Escape")]
    public float tiempoParaPerderJugador = 4f;
    public float velocidadParpadeo = 8f;
    private float temporizadorBusqueda = 0f;
    private float temporizadorActualizacionRuta = 0f;
    private float temporizadorGraciaVision = 0f;
    private Vector3 ultimaPosicionVista;

    [Header("Configuración del Cono de Visión")]
    public float distanciaVision = 7f;
    [Range(10, 180)] public float anguloVision = 75f;
    public float alturaMaxDeteccion = 1.1f;
    public int resolucionCono = 30;
    public LayerMask capaObstaculos;
    public MeshFilter mallaConoFiltro;

    [Header("Colores del Cono")]
    public Color colorPatrulla = new Color(1f, 0.9f, 0f, 0.35f);
    public Color colorAlerta = new Color(1f, 0f, 0f, 0.5f);
    public Color colorBusqueda = new Color(1f, 0.45f, 0f, 0.45f);

    [Header("Referencias del Jugador")]
    public Transform objetivoJugador;
    public PlayerController controladorJugador;

    private Mesh mallaVision;
    private Color colorActualCono;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.angularSpeed = 720f;
        agente.acceleration = aceleracionNormal;

        mallaVision = new Mesh();
        mallaVision.name = "MallaConoVision";

        if (mallaConoFiltro != null)
        {
            mallaConoFiltro.mesh = mallaVision;

            MeshRenderer rendererCono = mallaConoFiltro.GetComponent<MeshRenderer>();
            if (rendererCono == null)
            {
                rendererCono = mallaConoFiltro.gameObject.AddComponent<MeshRenderer>();
            }

            rendererCono.material = new Material(Shader.Find("Sprites/Default"));
            rendererCono.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            rendererCono.receiveShadows = false;
        }

        colorActualCono = colorPatrulla;

        if (agente != null && agente.enabled && agente.isOnNavMesh)
        {
            IrAPuntoAleatorio();
        }
    }

    void Update()
    {
        if (estadoActual == Estado.ArrestoCompletado)
        {
            return;
        }

        if (agente == null || !agente.enabled || !agente.isOnNavMesh)
        {
            DibujarConoDeVision();
            return;
        }

        if (CinematicaIntroNivel.EnCinematica)
        {
            agente.isStopped = true;
            return;
        }
        agente.isStopped = false;

        bool viendoAlJugador = EstaViendoAlJugador();

        // 1. LÓGICA DE ESTADOS SEGÚN VISIÓN
        if (viendoAlJugador)
        {
            if (estadoActual != Estado.Persiguiendo)
            {
                EstadisticasNivelManager.Instance?.RegistrarDeteccion();
                temporizadorActualizacionRuta = 0f;
            }

            estadoActual = Estado.Persiguiendo;
            ultimaPosicionVista = objetivoJugador.position;
            temporizadorBusqueda = tiempoParaPerderJugador;
            temporizadorGraciaVision = 0.25f;
            colorActualCono = colorAlerta;
        }
        else if (estadoActual == Estado.Persiguiendo)
        {
            temporizadorGraciaVision -= Time.deltaTime;
            if (temporizadorGraciaVision <= 0f)
            {
                estadoActual = Estado.Buscando;
                agente.autoBraking = true;
                agente.acceleration = aceleracionNormal;
                agente.SetDestination(ultimaPosicionVista);
            }
        }

        // 2. COMPORTAMIENTO DE CADA ESTADO
        if (estadoActual == Estado.Patrullando)
        {
            agente.speed = velocidadPatrulla;
            agente.acceleration = aceleracionNormal;
            agente.autoBraking = true;
            colorActualCono = colorPatrulla;

            if (!agente.pathPending && agente.remainingDistance < 0.5f)
            {
                IrAPuntoAleatorio();
            }
        }
        else if (estadoActual == Estado.Persiguiendo)
        {
            agente.speed = velocidadPersecucion;
            agente.acceleration = aceleracionPersecucion;
            agente.angularSpeed = 720f;
            agente.autoBraking = false;
            agente.stoppingDistance = 0f;

            temporizadorActualizacionRuta -= Time.deltaTime;
            if (objetivoJugador != null && temporizadorActualizacionRuta <= 0f)
            {
                temporizadorActualizacionRuta = 0.05f;

                NavMeshHit hit;
                if (NavMesh.SamplePosition(objetivoJugador.position, out hit, 2.5f, NavMesh.AllAreas))
                {
                    agente.SetDestination(hit.position);
                }
                else
                {
                    agente.SetDestination(objetivoJugador.position);
                }
            }
        }
        else if (estadoActual == Estado.Buscando)
        {
            agente.speed = velocidadBusqueda;
            agente.acceleration = aceleracionNormal;
            agente.autoBraking = true;
            temporizadorBusqueda -= Time.deltaTime;

            float onda = (Mathf.Sin(Time.time * velocidadParpadeo) + 1f) * 0.5f;
            Color naranjaTenue = new Color(colorBusqueda.r, colorBusqueda.g, colorBusqueda.b, 0.12f);
            colorActualCono = Color.Lerp(naranjaTenue, colorBusqueda, onda);

            if (temporizadorBusqueda <= 0f)
            {
                estadoActual = Estado.Patrullando;
                colorActualCono = colorPatrulla;
                IrAPuntoAleatorio();
            }
        }

        // 3. Dibujar el cono actualizado
        DibujarConoDeVision();
    }

    bool EstaViendoAlJugador()
    {
        if (objetivoJugador == null)
        {
            return false;
        }

        float diferenciaAltura = Mathf.Abs(objetivoJugador.position.y - transform.position.y);
        if (diferenciaAltura > alturaMaxDeteccion)
        {
            return false;
        }

        Vector3 direccionAlJugador = (objetivoJugador.position - transform.position);
        direccionAlJugador.y = 0f;
        float distancia = direccionAlJugador.magnitude;

        if (distancia > distanciaVision)
        {
            return false;
        }

        Vector3 dirHorizontal = direccionAlJugador.normalized;
        float angulo = Vector3.Angle(transform.forward, dirHorizontal);
        if (angulo > anguloVision * 0.5f)
        {
            return false;
        }

        if (Physics.Raycast(transform.position, dirHorizontal, distancia, capaObstaculos))
        {
            return false;
        }

        return true;
    }

    void IrAPuntoAleatorio()
    {
        if (agente == null || !agente.enabled || !agente.isOnNavMesh)
        {
            return;
        }

        Vector3 direccionAleatoria = Random.insideUnitSphere * radioDePatrulla;
        direccionAleatoria += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(direccionAleatoria, out hit, radioDePatrulla, NavMesh.AllAreas))
        {
            agente.SetDestination(hit.position);
        }
    }

    void DibujarConoDeVision()
    {
        if (mallaConoFiltro == null)
        {
            return;
        }

        int pasos = Mathf.RoundToInt(resolucionCono);
        float pasoAngulo = anguloVision / pasos;

        Vector3[] vertices = new Vector3[pasos + 2];
        Color[] colores = new Color[vertices.Length];
        int[] triangulos = new int[pasos * 3];

        vertices[0] = Vector3.zero;
        colores[0] = colorActualCono;

        for (int i = 0; i <= pasos; i++)
        {
            float anguloActual = -anguloVision * 0.5f + pasoAngulo * i;
            Vector3 dirGlobal = Quaternion.Euler(0, anguloActual, 0) * transform.forward;
            Vector3 puntoFinal;

            RaycastHit hit;
            if (Physics.Raycast(transform.position, dirGlobal, out hit, distanciaVision, capaObstaculos))
            {
                puntoFinal = mallaConoFiltro.transform.InverseTransformPoint(hit.point);
            }
            else
            {
                Vector3 puntoLejano = transform.position + dirGlobal * distanciaVision;
                puntoFinal = mallaConoFiltro.transform.InverseTransformPoint(puntoLejano);
            }

            vertices[i + 1] = puntoFinal;
            colores[i + 1] = colorActualCono;

            if (i < pasos)
            {
                triangulos[i * 3] = 0;
                triangulos[i * 3 + 1] = i + 1;
                triangulos[i * 3 + 2] = i + 2;
            }
        }

        mallaVision.Clear();
        mallaVision.vertices = vertices;
        mallaVision.triangles = triangulos;
        mallaVision.colors = colores;
        mallaVision.RecalculateNormals();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (estadoActual == Estado.ArrestoCompletado)
        {
            return;
        }

        PlayerController player = collision.transform.root.GetComponent<PlayerController>();
        if (player != null)
        {
            estadoActual = Estado.ArrestoCompletado;
            if (agente != null && agente.enabled && agente.isOnNavMesh)
            {
                agente.isStopped = true;
            }
            player.ArrestarJugador();
        }
    }

    public bool InvestigarSonido(Vector3 posicionSonido)
    {
        if (agente == null || !agente.enabled || !agente.isOnNavMesh)
        {
            return false;
        }

        if (estadoActual == Estado.Persiguiendo || estadoActual == Estado.ArrestoCompletado)
        {
            return false;
        }

        NavMeshHit hit;
        if (NavMesh.SamplePosition(posicionSonido, out hit, 3f, NavMesh.AllAreas))
        {
            estadoActual = Estado.Buscando;
            agente.autoBraking = true;
            agente.acceleration = aceleracionNormal;
            ultimaPosicionVista = hit.position;
            temporizadorBusqueda = tiempoParaPerderJugador;
            agente.SetDestination(hit.position);
            return true;
        }

        return false;
    }
}