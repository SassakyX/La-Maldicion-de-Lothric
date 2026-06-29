using UnityEngine;

public class Calavera : MonoBehaviour
{
    [Header("Configuración de la Calavera")]
    public float velocidad = 2f;
    public int dano = 10;


    [Range(0f, 1f)]
    public float intensidadGiro = 0.5f;

    private Transform jugador;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 3f);

        rb = GetComponent<Rigidbody2D>();

       
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            jugador = playerObj.transform;


            Vector2 direccionInicial = (jugador.position - transform.position).normalized;
            rb.linearVelocity = direccionInicial * velocidad;
        }

    }
    void FixedUpdate()
    {
        if (jugador != null)
        {

            Vector2 direccionDeseada = (jugador.position - transform.position).normalized;


            Vector2 nuevaVelocidad = Vector2.Lerp(rb.linearVelocity.normalized, direccionDeseada, intensidadGiro * Time.fixedDeltaTime * 10f).normalized;


            rb.linearVelocity = nuevaVelocidad * velocidad;

            float angulo = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angulo);
        }
    }
    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D col)
    {
        // Si choca con Henry, le cobra el daño y desaparece
        if (col.CompareTag("Player"))
        {
            col.GetComponentInParent<ControladorDeJugador>()?.RecibirDanoJugador(dano, transform);
            Destroy(gameObject);
        }
        // Si choca con una pared o el piso (Asegúrate de que tus pisos tengan el Tag "Suelo")
        else if (col.CompareTag("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}
