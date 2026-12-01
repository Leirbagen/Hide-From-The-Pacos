using UnityEngine;
using UnityEditor;
using System.IO;

public class GeneradorCirculoUI
{
    [MenuItem("Tools/Generar Circulo UI HD")]
    public static void GenerarCirculo()
    {
        int tamano = 512;
        Texture2D textura = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        float radio = tamano * 0.5f;
        Vector2 centro = new Vector2(radio, radio);

        for (int y = 0; y < tamano; y++)
        {
            for (int x = 0; x < tamano; x++)
            {
                float distancia = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), centro);

                float alpha = Mathf.Clamp01(radio - distancia);
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        textura.Apply();

        if (!Directory.Exists("Assets/Sprites"))
        {
            Directory.CreateDirectory("Assets/Sprites");
        }

        string ruta = "Assets/Sprites/CirculoHD.png";
        File.WriteAllBytes(ruta, textura.EncodeToPNG());
        AssetDatabase.Refresh();
        Debug.Log("Sprite generado en: " + ruta);
    }
}