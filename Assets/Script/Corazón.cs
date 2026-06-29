using UnityEngine;

public class Corazón : MonoBehaviour
{
    [Header("Ajustes de Recuperación")]
    public int curacionVida = 30;         
    public float curacionStamina = 20f;

    [Header("Efecto Flotante (Juice)")]
    public float velocidadFlote = 3f;  
    public float alturaFlote = 0.15f;  
    private Vector3 posicionInicial;
    void Start()
    {

        posicionInicial = transform.position;
    }
    void Update()
    {
      
        float nuevaY = posicionInicial.y + Mathf.Sin(Time.time * velocidadFlote) * alturaFlote;

    
        transform.position = new Vector3(transform.position.x, nuevaY, transform.position.z);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos si lo que chocó con el corazón tiene el Tag del jugador
        if (collision.CompareTag("Player"))
        {
            // Buscamos el script en el objeto o en su padre (por si acaso)
            ControladorDeJugador henry = collision.GetComponentInParent<ControladorDeJugador>();

            if (henry != null)
            {
                // Le pasamos los nutrientes a Henry
                henry.CurarVidaYStamina(curacionVida, curacionStamina);

                // El corazón se destruye para que no lo agarre dos veces
                Destroy(gameObject);
            }
        }
    }
}
