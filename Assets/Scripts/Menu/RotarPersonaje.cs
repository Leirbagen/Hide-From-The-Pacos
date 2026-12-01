using UnityEngine;

public class RotarPersonaje : MonoBehaviour
{
    public float velocidadRotacion = 40f;

    private void Update()
    {
        transform.Rotate(0f, velocidadRotacion * Time.deltaTime, 0f);
    }
}