using UnityEngine;

public class Flotar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Configuración del Flote")]
    public float amplitud = 15f; // Cuántos píxeles sube y baja
    public float velocidad = 2f; // Qué tan rápido hace el ciclo

    private RectTransform rectTransform;
    private Vector2 posicionInicial;

    void Start()
    {
        // Como es un elemento de UI (Canvas), usamos RectTransform
        rectTransform = GetComponent<RectTransform>();

        // Guardamos la posición original donde acomodaste el título en el Editor
        posicionInicial = rectTransform.anchoredPosition;
    }

    void Update()
    {
        // Calculamos la nueva posición en Y usando la onda senoidal basada en el tiempo del juego
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * velocidad) * amplitud;

        // Le asignamos esa nueva posición al título, manteniendo su X original
        rectTransform.anchoredPosition = new Vector2(posicionInicial.x, nuevaY);
    }
}
