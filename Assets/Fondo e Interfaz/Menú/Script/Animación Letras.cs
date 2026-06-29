using UnityEngine;
using UnityEngine.EventSystems;

public class AnimaciónLetras : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 escalaOriginal;

    [Header("Configuración del Efecto")]
    public float multiplicador = 1.2f; // Crecerá un 20% por defecto

    void Start()
    {
        // Guardamos el tamaño original al arrancar la escena
        escalaOriginal = transform.localScale;
    }

    // Se ejecuta SOLITO cuando el puntero del mouse ENTRA al área del botón
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = escalaOriginal * multiplicador;
    }

    // Se ejecuta SOLITO cuando el puntero del mouse SALE del área
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = escalaOriginal;
    }
}
