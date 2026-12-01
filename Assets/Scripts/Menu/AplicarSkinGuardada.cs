using UnityEngine;

public class AplicarSkinGuardada : MonoBehaviour
{
    public Renderer mallaPersonaje;
    public Material[] materialesSkins; 

    private void Start()
    {
        int skinGuardada = PlayerPrefs.GetInt("SkinEquipada", 0);

        if (mallaPersonaje != null && skinGuardada >= 0 && skinGuardada < materialesSkins.Length)
        {
            mallaPersonaje.material = materialesSkins[skinGuardada];
        }
    }
}