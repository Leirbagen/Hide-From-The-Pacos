using System.Collections.Generic;
using UnityEngine;

public class ObjetoDistraccion : MonoBehaviour
{
    [Header("Configuración de Ruido")]
    public float radioDeRuido = 10f;            // Qué tan lejos escuchan los Pacos
    public float velocidadMinimaImpacto = 3f;   // Fuerza mínima del golpe para hacer ruido
    public float tiempoEntreRuidos = 1f;        // Evita activar el ruido varias veces en un solo rebote

    private float tiempoUltimoRuido = -10f;

    private void OnCollisionEnter(Collision collision)
    {
        // Evita que suene si acaba de sonar hace menos de 1 segundo
        if (Time.time - tiempoUltimoRuido < tiempoEntreRuidos)
        {
            return;
        }

        // Evita que haga ruido solo por tocar al jugador al agarrarlo
        if (collision.transform.root.GetComponent<PlayerController>() != null)
        {
            return;
        }

        // Solo alerta a los Pacos si el impacto fue fuerte (al lanzarlo)
        if (collision.relativeVelocity.magnitude >= velocidadMinimaImpacto)
        {
            tiempoUltimoRuido = Time.time;
            AlertarPacosCercanos();
        }
    }

    private void AlertarPacosCercanos()
    {
        Collider[] collidersCercanos = Physics.OverlapSphere(transform.position, radioDeRuido);
        HashSet<PacoAI> pacosYaAlertados = new HashSet<PacoAI>();

        for (int i = 0; i < collidersCercanos.Length; i++)
        {
            PacoAI paco = collidersCercanos[i].GetComponentInParent<PacoAI>();
            if (paco != null && !pacosYaAlertados.Contains(paco))
            {
                pacosYaAlertados.Add(paco);
                if (paco.InvestigarSonido(transform.position))
                {
                    EstadisticasNivelManager.Instance?.RegistrarPacoDistraido();
                }
            }
        }
    }

    // Dibuja un círculo amarillo en la escena al seleccionar el objeto para ver su alcance
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeRuido);
    }
}