using UnityEngine;

public class ZonaTutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private int numeroZona = 1; // 1 = Después de la puerta, 2 = Zona de salto

    private bool yaActivada = false;

    private void Awake()
    {
        if (tutorialManager == null)
        {
            tutorialManager = FindFirstObjectByType<TutorialManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (yaActivada) return;

        // Detecta al jugador sin depender de Tags
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            yaActivada = true;
            if (tutorialManager != null)
            {
                tutorialManager.NotificarZonaAlcanzada(numeroZona);
            }
        }
    }
}