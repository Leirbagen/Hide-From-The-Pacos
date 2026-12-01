using UnityEngine;
using TMPro;

public class MostrarDatosUI : MonoBehaviour
{
    public TextMeshProUGUI textoDinero;
    public TextMeshProUGUI textoNivel;

    private void Start()
    {
        ActualizarDatos();
    }

    public void ActualizarDatos()
    {
        if (textoDinero != null)
        {
            textoDinero.text = ProgresoJugador.ObtenerDinero() + " Bs";
        }

        if (textoNivel != null)
        {
            textoNivel.text = ProgresoJugador.ObtenerNivel().ToString();
        }
    }
}