using System.Collections;
using UnityEngine;

public class Enemigo2 : MonoBehaviour
{
    [Header("Estadísticas")]
    public int vidaMaxima = 150;
    private int vidaActual;
    public float velocidadHuida = 3f;

    [Header("Distancias y Tiempos")]
    public float distanciaHuir = 3f;     
    public float distanciaMelee = 2f;  
    public float distanciaRango = 8f;  
    public float tiempoEntreAtaques = 4f;
    private float tiempoProximoAtaque;

    [Header("Drop de Botín")]
    public GameObject prefabCorazon; 
    [Range(0f, 100f)] public float probabilidadDrop = 100f;

    [Header("Modo Emboscada (Despertar)")]
    public float distanciaDespertar = 6f; 
    private bool estaDormido = true;
    private bool estaDespertando = false;


    [Header("Juice y Efectos Visuales")]
    public SpriteRenderer spriteMago; 
    public Color colorGolpe = Color.red; 
    private Color colorOriginal;

    [Header("Ataque Melé")]
    public Transform puntoAtaqueMelee;
    public float radioMelee = 0.8f;
    public int danoMelee = 30;
    public LayerMask capaJugador;

    [Header("Ataque Rango")]
    public GameObject prefabCalavera;
    public Transform puntoDisparo;

    [Header("Componentes")]
    public Animator anim;
    public Rigidbody2D rb;
    private Transform jugador;
    private bool estaMuerto = false;
    private bool estaAtacando = false;
    private bool isFacingRight = false; // Ajusta según hacia dónde mire tu sprite original
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        vidaActual = vidaMaxima;
        jugador = GameObject.FindGameObjectWithTag("Player").transform;
        if (spriteMago != null)
            colorOriginal = spriteMago.color;
    }

    // Update is called once per frame
    void Update()
    {
        if (estaMuerto || jugador == null) return;
        if (jugador == null)
        {

            return;
        }
        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        // --- LÓGICA DE DORMIDO ---
        if (estaDormido)
        {
            if (distanciaAlJugador <= distanciaDespertar)
            {

                IniciarDespertar();
            }
            return;
        }

        if (estaDespertando) return;

        // --- COMBATE NORMAL (CORREGIDO) ---
        if (!estaAtacando) MirarAlJugador();

        if (!estaAtacando)
        {
            // 1. ¡Está en tu cara! Suelta el combo de dos golpes
            if (distanciaAlJugador <= distanciaMelee && Time.time >= tiempoProximoAtaque)
            {

                IniciarAtaque("AtacarMelee");
            }
            // 2. Está en la zona de peligro corto (Menos de la distancia de huida)
            else if (distanciaAlJugador <= distanciaHuir)
            {
                // Si ya puede atacar, pero aún no llega a distancia melé, flota hacia Henry
                if (Time.time >= tiempoProximoAtaque)
                {

                    AcercarseAlJugador();
                }
                // Si ya atacó y está en cooldown, aplica la de patitas pa qué las quiero y huye
                else
                {

                    HuirDelJugador();
                }
            }
            // 3. Está a buena distancia lejana: Invoca la calavera
            else if (distanciaAlJugador <= distanciaRango && Time.time >= tiempoProximoAtaque)
            {

                IniciarAtaque("Invocar");
            }
            // 4. Si está muy lejos o esperando tranquilo fuera de rango
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            }
        }
    }
    private void IniciarDespertar()
    {
        estaDormido = false;
        estaDespertando = true;
        anim.SetTrigger("Awake"); // Llama a tu animación de despertar
    }
    private void IniciarAtaque(string triggerAnimacion)
    {
        estaAtacando = true;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // Frena en seco para atacar
        anim.SetTrigger(triggerAnimacion);
        tiempoProximoAtaque = Time.time + tiempoEntreAtaques;
    }
    private void HuirDelJugador()
    {

        float direccionHuida = (transform.position.x > jugador.position.x) ? 1f : -1f;
        rb.linearVelocity = new Vector2(direccionHuida * velocidadHuida, rb.linearVelocity.y);
    }
    public void TerminarDespertar()
    {
        estaDespertando = false;
        // Al terminar, el Animator pasará automáticamente a Idle y el código de combate se activará
    }
    private void MirarAlJugador()
    {
        if (jugador.position.x > transform.position.x && !isFacingRight ||
            jugador.position.x < transform.position.x && isFacingRight)
        {
            isFacingRight = !isFacingRight;
            Vector3 escala = transform.localScale;
            escala.x *= -1f;
            transform.localScale = escala;
        }
    }

    public void EjecutarGolpeMelee()
    {

        Collider2D jugadorGolpeado = Physics2D.OverlapCircle(puntoAtaqueMelee.position, radioMelee, capaJugador);
        if (jugadorGolpeado != null)
        {

            ControladorDeJugador scriptHenry = jugadorGolpeado.GetComponentInParent<ControladorDeJugador>();

            if (scriptHenry != null)
            {

                scriptHenry.RecibirDanoJugador(danoMelee, transform);
            }

        }
    }
    public void LanzarCalavera()
    {

        if (prefabCalavera != null && puntoDisparo != null)
        {
            Instantiate(prefabCalavera, puntoDisparo.position, Quaternion.identity);
        }
    }
    public void TerminarAtaque()
    {

        estaAtacando = false;
    }
    public void RecibirDano(int cantidad)
    {
        // Si le pegan mientras duerme o despierta, opcionalmente podrías despertarlo de golpe,
        // pero por ahora recibe el daño normal.
        if (estaMuerto) return;

        vidaActual -= cantidad;
        anim.SetTrigger("Herido");
        StartCoroutine(EfectoHitStopYFlash());
        if (vidaActual <= 0)
        {
            estaMuerto = true;
            anim.SetTrigger("Muerte");
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
            GetComponent<Collider2D>().enabled = false;
            if (Controlador_Nivel.instancia != null) Controlador_Nivel.instancia.RegistrarMuerteEnemigo();
            IntentarSoltarCorazon();
            this.enabled = false;
            Destroy(gameObject, 3f);
        }
    }
    private IEnumerator EfectoHitStopYFlash()
    {

        if (spriteMago != null) spriteMago.color = colorGolpe;
        


        Time.timeScale = 0.2f;


        yield return new WaitForSecondsRealtime(0.08f);


        Time.timeScale = 1f;


        if (spriteMago != null) spriteMago.color = colorOriginal;
    }
    private void AcercarseAlJugador()
    {
      
        float direccionHaciaJugador = (jugador.position.x > transform.position.x) ? 1f : -1f;
        rb.linearVelocity = new Vector2(direccionHaciaJugador * velocidadHuida, rb.linearVelocity.y);
    }
    private void IntentarSoltarCorazon()
    {
        if (prefabCorazon != null)
        {
            // Genera un número al azar entre 0 y 100
            float dado = Random.Range(0f, 100f);
            if (dado <= probabilidadDrop)
            {
                Instantiate(prefabCorazon, transform.position, Quaternion.identity);
            }
        }
    }
    void OnDrawGizmosSelected()
    {
        if (puntoAtaqueMelee != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(puntoAtaqueMelee.position, radioMelee);
        }

        // Dibujamos el rango de despertar en amarillo para que lo acomodes facilito en Unity
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaDespertar);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, distanciaMelee);
    }
}
