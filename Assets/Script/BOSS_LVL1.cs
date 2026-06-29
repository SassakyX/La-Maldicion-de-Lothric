using System.Collections;
using UnityEngine;

public class BOSS_LVL1 : MonoBehaviour
{
    public enum EstadosJefe { Idle, Caminando, Atacando, RecibiendoDano, Muerto }
    [Header("Estado Actual")]
    public EstadosJefe estadoActual = EstadosJefe.Idle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Estadísticas")]
    public int vidaMaxima = 500;
    private int vidaActual;
    public float velocidadCaminar = 3.5f;
    public float distanciaAtaque = 3.0f;
    public float tiempoEntreAtaques = 3.5f;
    private float cronometroAtaque;

    [Header("Ataque Básico (Precisión)")]
    public Transform puntoGolpe;
    public float radioGolpe = 1.5f;
    public LayerMask capaJugador; 
    public int danoAtaque = 35;

    [Header("Fase 2 (El Relevo)")]
    public GameObject prefabFase2;

    [Header("Referencias")]
    private Transform henry;
    private Animator anim;
    private Rigidbody2D rb;
    private bool mirandoDerecha = false;

    void Start()
    {
        vidaActual = vidaMaxima;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        // Buscamos a Henry por su Tag al toque
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) henry = playerObj.transform;
    }
    void Update()
    {
        if (estadoActual == EstadosJefe.Muerto || estadoActual == EstadosJefe.RecibiendoDano) return;

        // Medimos la distancia horizontal con Henry
        float distanciaX = Mathf.Abs(transform.position.x - henry.position.x);

        // Control del reloj para poder volver a atacar
        cronometroAtaque += Time.deltaTime;

        // LÓGICA DE LA MÁQUINA DE ESTADOS
        switch (estadoActual)
        {
            case EstadosJefe.Idle:
                anim.SetBool("Caminando", false);
                GirarHaciaJugador();

                if (distanciaX <= distanciaAtaque && cronometroAtaque >= tiempoEntreAtaques)
                {
                    IniciarAtaque();
                }
                else if (distanciaX > distanciaAtaque)
                {
                    estadoActual = EstadosJefe.Caminando;
                }
                break;

            case EstadosJefe.Caminando:
                anim.SetBool("Caminando", true);
                GirarHaciaJugador();

                // Movimiento horizontal hacia Henry
                Vector2 destinoX = new Vector2(henry.position.x, transform.position.y);
                transform.position = Vector2.MoveTowards(transform.position, destinoX, velocidadCaminar * Time.deltaTime);

                // Si se pega lo suficiente, saca el machete
                if (distanciaX <= distanciaAtaque)
                {
                    if (cronometroAtaque >= tiempoEntreAtaques) IniciarAtaque();
                    else estadoActual = EstadosJefe.Idle;
                }
                break;

            case EstadosJefe.Atacando:
                // Nos quedamos quietos mientras dura la animación de golpe
                rb.linearVelocity = Vector2.zero;
                break;
        }
    }

    void IniciarAtaque()
    {
        cronometroAtaque = 0f;
        estadoActual = EstadosJefe.Atacando;
        anim.SetTrigger("Ataque"); // Dispara tu animación de ataque básico
    }

    public void EventoGolpePreciso()
    {
        if (estadoActual == EstadosJefe.Muerto) return;

        // Crea una esfera invisible en el punto de golpe para ver si Henry estaba ahí
        Collider2D hitJugador = Physics2D.OverlapCircle(puntoGolpe.position, radioGolpe, capaJugador);

        if (hitJugador != null)
        {

            ControladorDeJugador scriptHenry = hitJugador.GetComponentInParent<ControladorDeJugador>();

            if (scriptHenry != null)
            {

                scriptHenry.RecibirDanoJugador(danoAtaque, transform);
            }
        }
    }

    // Esta función la llamas al FINAL de tu clip de ataque para regresar al juego
    public void FinAnimacionAtaque()
    {
        if (estadoActual != EstadosJefe.Muerto)
        {
            estadoActual = EstadosJefe.Idle;
        }
    }

    public void RecibirDano(int cantidad)
    {
        if (estadoActual == EstadosJefe.Muerto) return;

        vidaActual -= cantidad;
        Debug.Log($"👹 Vida del Jefe: {vidaActual}/{vidaMaxima}");

        estadoActual = EstadosJefe.RecibiendoDano;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Dano"); 

        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            StartCoroutine(RutinaRecuperacionDano());
        }
    }

    IEnumerator RutinaRecuperacionDano()
    {
        yield return new WaitForSeconds(0.4f); 
        if (estadoActual != EstadosJefe.Muerto) estadoActual = EstadosJefe.Idle;
    }

    void Morir()
    {
        estadoActual = EstadosJefe.Muerto;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Muerte"); 


        if (Controlador_Nivel.instancia != null)
        {
            Controlador_Nivel.instancia.IniciarCinematicaFase2(this.transform, this.gameObject);
        }
    }



    void GirarHaciaJugador()
    {
        if ((henry.position.x > transform.position.x && !mirandoDerecha) ||
            (henry.position.x < transform.position.x && mirandoDerecha))
        {
            mirandoDerecha = !mirandoDerecha;
            transform.Rotate(0f, 180f, 0f);
        }
    }


    void OnDrawGizmosSelected()
    {
        if (puntoGolpe == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoGolpe.position, radioGolpe);
    }
}
