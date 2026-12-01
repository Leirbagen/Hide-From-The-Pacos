using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuPrincipalManager : MonoBehaviour
{
    [SerializeField] private Button botonJugar;
    [SerializeField] private GameObject panelAvisoDemo;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ActualizarEstadoBotonJugar();
        VerificarAvisoDemo();
    }

    public void CargarEscena(string nombreEscena)
    {
        if (nombreEscena == "Nivel1" && !ProgresoJugador.TutorialCompletado())
        {
            return;
        }

        SceneManager.LoadScene(nombreEscena);
    }

    private void ActualizarEstadoBotonJugar()
    {
        if (botonJugar != null)
        {
            botonJugar.interactable = ProgresoJugador.TutorialCompletado();
        }
    }

    private void VerificarAvisoDemo()
    {
        if (panelAvisoDemo == null)
        {
            return;
        }

        if (ProgresoJugador.DebeMostrarAvisoDemo())
        {
            panelAvisoDemo.SetActive(true);
            ProgresoJugador.MarcarAvisoDemoMostrado();
        }
        else
        {
            panelAvisoDemo.SetActive(false);
        }
    }

    public void CerrarAvisoDemo()
    {
        if (panelAvisoDemo != null)
        {
            panelAvisoDemo.SetActive(false);
        }
    }

    public void SalirDelJuego()
    {
        Application.Quit();
    }
}