using UnityEngine;

public class Paloma : MonoBehaviour
{
    [Header("Ajustes de Vuelo")]
    public float velocidad = 4f; 
    public float tiempoDeVida = 15f;
    public bool vuelaHaciaLaIzquierda = true; 

    void Start()
    {
        // Programamos su autodestrucción apenas nace
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        // Elegimos la dirección
        Vector2 direccion = vuelaHaciaLaIzquierda ? Vector2.left : Vector2.right;

        // La hacemos volar suavemente
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }
}