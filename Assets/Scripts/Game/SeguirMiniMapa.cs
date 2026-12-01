using UnityEngine;

public class SeguirMinimapa : MonoBehaviour
{
    public Transform jugador;
    public float altura = 25f;

    private void LateUpdate()
    {
       
        Vector3 nuevaPosicion = jugador.position;
        nuevaPosicion.y = altura;
        transform.position = nuevaPosicion;
    }
}