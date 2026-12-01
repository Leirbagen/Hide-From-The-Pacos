using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TiendaManager : MonoBehaviour
{
    [Header("UI Superior")]
    public TextMeshProUGUI textoDinero;
    public TextMeshProUGUI textoNivel;

    [Header("Catálogo de Skins")]
    public ItemTienda[] itemsTienda;

    private void Start()
    {
        ActualizarInterfaz();
    }

    public void ActualizarInterfaz()
    {
        int dineroActual = ProgresoJugador.ObtenerDinero();
        int nivelActual = ProgresoJugador.ObtenerNivel();

        if (textoDinero != null)
        {
            textoDinero.text = dineroActual + " Bs";
        }

        if (textoNivel != null)
        {
            textoNivel.text = nivelActual.ToString();
        }

        for (int i = 0; i < itemsTienda.Length; i++)
        {
            ItemTienda item = itemsTienda[i];

            if (ProgresoJugador.TieneSkin(item.indiceSkin))
            {
                item.botonCompra.interactable = false;
                item.textoEstado.text = "COMPRADO";

                if (item.panelBloqueado != null)
                {
                    item.panelBloqueado.SetActive(false);
                }
            }
            else if (nivelActual < item.nivelRequerido)
            {
                item.botonCompra.interactable = false;
                item.textoEstado.text = "Nivel " + item.nivelRequerido + " Requerido";

                if (item.panelBloqueado != null)
                {
                    item.panelBloqueado.SetActive(true);
                }
            }
            else if (dineroActual < item.precioBs)
            {
                item.botonCompra.interactable = false;
                item.textoEstado.text = item.precioBs + " Bs";

                if (item.panelBloqueado != null)
                {
                    item.panelBloqueado.SetActive(false);
                }
            }
            else
            {
                item.botonCompra.interactable = true;
                item.textoEstado.text = "Comprar: " + item.precioBs + " Bs";

                if (item.panelBloqueado != null)
                {
                    item.panelBloqueado.SetActive(false);
                }
            }
        }
    }

    public void ComprarItem(int indiceEnLista)
    {
        ItemTienda item = itemsTienda[indiceEnLista];

        if (ProgresoJugador.TieneSkin(item.indiceSkin))
        {
            return;
        }

        if (ProgresoJugador.ObtenerNivel() < item.nivelRequerido)
        {
            return;
        }

        if (ProgresoJugador.GastarDinero(item.precioBs))
        {
            ProgresoJugador.DesbloquearSkin(item.indiceSkin);
            ActualizarInterfaz();
        }
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }

    public void DarRecursosDePrueba()
    {
        ProgresoJugador.AgregarDinero(50);
        ProgresoJugador.AgregarExperiencia(100);
        ActualizarInterfaz();
    }
}

[System.Serializable]
public class ItemTienda
{
    public string nombreSkin;
    public int indiceSkin;
    public int precioBs;
    public int nivelRequerido;
    public Button botonCompra;
    public TextMeshProUGUI textoEstado;
    public GameObject panelBloqueado;
}