using UnityEngine;
using UnityEngine.UI;

public class IndicadorAgarre : MonoBehaviour
{
    [Header("Referencias de UI")]
    public GameObject circuloObjeto;         // Arrastra 'CirculoObjeto'
    public Image iconoObjeto;                // Arrastra 'IconoObjeto'

    [Header("Animación")]
    public float velocidadAnimacion = 14f;   // Qué tan rápido se estira y encoge

    private RectTransform rectPanel;
    private RectTransform rectCirculo;
    private float anchoOriginal;
    private float altoOriginal;
    private float anchoActual;
    private bool estaAgarrando;

    private void Awake()
    {
        rectPanel = GetComponent<RectTransform>();

        if (circuloObjeto != null)
        {
            rectCirculo = circuloObjeto.GetComponent<RectTransform>();
            anchoOriginal = rectCirculo.sizeDelta.x;
            altoOriginal = rectCirculo.sizeDelta.y;
        }
    }

    private void Start()
    {
        // Inicia cerrado sin animación al arrancar la escena
        estaAgarrando = false;
        anchoActual = 0f;

        if (circuloObjeto != null)
        {
            rectCirculo.sizeDelta = new Vector2(0f, altoOriginal);
            rectCirculo.localScale = Vector3.zero;
            circuloObjeto.SetActive(false);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(rectPanel);
    }

    private void Update()
    {
        if (circuloObjeto == null) return;

        float anchoMeta = 0f;
        Vector3 escalaMeta = Vector3.zero;

        if (estaAgarrando)
        {
            anchoMeta = anchoOriginal;
            escalaMeta = Vector3.one;
        }

        // Interpola suavemente el ancho y la escala del círculo
        anchoActual = Mathf.Lerp(anchoActual, anchoMeta, Time.deltaTime * velocidadAnimacion);
        rectCirculo.sizeDelta = new Vector2(anchoActual, altoOriginal);
        rectCirculo.localScale = Vector3.Lerp(rectCirculo.localScale, escalaMeta, Time.deltaTime * velocidadAnimacion);

        // Obliga al Content Size Fitter a actualizar la cápsula en cada frame
        LayoutRebuilder.ForceRebuildLayoutImmediate(rectPanel);

        // Cuando termina de cerrarse, lo apaga para quitar el espacio sobrante del layout
        if (!estaAgarrando && circuloObjeto.activeSelf && anchoActual < 1f)
        {
            anchoActual = 0f;
            rectCirculo.sizeDelta = new Vector2(0f, altoOriginal);
            rectCirculo.localScale = Vector3.zero;
            circuloObjeto.SetActive(false);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectPanel);
        }
    }

    public void ActivarAgarre(Sprite spriteDelObjeto)
    {
        estaAgarrando = true;

        if (iconoObjeto != null && spriteDelObjeto != null)
        {
            iconoObjeto.sprite = spriteDelObjeto;
        }

        if (circuloObjeto != null && !circuloObjeto.activeSelf)
        {
            circuloObjeto.SetActive(true);
        }
    }

    public void DesactivarAgarre()
    {
        estaAgarrando = false;
    }
}