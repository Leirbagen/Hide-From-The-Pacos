using UnityEngine;
using UnityEngine.SceneManagement;

public class ArmarioManager : MonoBehaviour
{
    [Header("Referencias del Personaje")]
    public Renderer mallaPersonaje;

    [Header("Skins Disponibles")]
    public Material[] materialesSkins;

    [Header("Botones del Grid (en orden: 0, 1, 2)")]
    public GameObject[] botonesSkins;

    private void Start()
    {
        for (int i = 0; i < botonesSkins.Length; i++)
        {
            bool estaDesbloqueada = ProgresoJugador.TieneSkin(i);
            botonesSkins[i].SetActive(estaDesbloqueada);
        }

        int skinGuardada = PlayerPrefs.GetInt("SkinEquipada", 0);
        AplicarMaterial(skinGuardada);
    }

    // Esta función la conectas al OnClick() de cada botón del Grid (pasando 0, 1 o 2)
    public void SeleccionarSkin(int indiceSkin)
    {
        AplicarMaterial(indiceSkin);

        // Guardamos el índice en el disco para que no se pierda al cambiar de escena
        PlayerPrefs.SetInt("SkinEquipada", indiceSkin);
        PlayerPrefs.Save();
    }

    private void AplicarMaterial(int indice)
    {
        if (mallaPersonaje != null && indice >= 0 && indice < materialesSkins.Length)
        {
            mallaPersonaje.material = materialesSkins[indice];
        }
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }
}