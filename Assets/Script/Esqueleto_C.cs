using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class Esqueleto_C : MonoBehaviour
{
    // Los estados del esqueleto unu

    public Estado estadoActual = Estado.Patrullando;
    public enum Estado { Patrullando, Persiguiendo, Atacando, Esquivando, RecibiendoDano, Muerto }
    [Header("Referencias")]
    public Transform jugador;
    public Animator anim;
    public Rigidbody2D rb;
    public CapsuleCollider2D colisionador;

    [Header("Ataque al Jugador")]
    public int danoAtaque = 20;
    public float distanciaParaAtacar = 1.5f; 
    public float tiempoEntreAtaques = 0.8f; // Cooldown para que no sea una metralleta
    private float ultimoAtaque;

    public Transform puntoAtaqueEnemigo; 
    public float radioAtaqueEnemigo = 0.8f;

    [Header("Juice de Daño")]
    public SpriteRenderer spriteRendererEnemigo; // Arrastra aquí el SpriteRenderer de tu esqueleto
    public Color colorDano = Color.red; // Color al que cambiará
    public float duracionFlash = 0.15f; // Cuánto tiempo se queda rojo

    public float fuerzaRetrocesoX = 3f; // Qué tan fuerte lo empujas atrás
    public float fuerzaRetrocesoY = 2f; // Pequeño saltito hacia arrib

    [Header("Movimiento y Velocidad")]
    public float velocidadCaminar = 1.7f;
    public float velocidadCorrer = 3.9f;
    private float velocidadActual;
    private bool decidioCorrer = false; // Aqu� guardamos el 50/50

    //Sistema de patrulla independiente
    [Header("Patrulla Autom�tica")]
    public float distanciaIzquierda = 10f;
    public float distanciaDerecha = 10f;
    private float limiteIzquierdo;
    private float limiteDerecho;
    private float objetivoActualX;

    [Header("Rangos (Visi�n y Combate)")]
    public float rangoVision = 7f;
    public float rangoAtaque = 1.5f;
    public float vida = 75;

    [Header("Esquive (Salto hacia atr�s)")]
    public float fuerzaSaltoY = 3f;
    public float fuerzaSaltoX = 3f;
    public float probabilidadEsquive = 0.9f; // 30% de chance de esquivar cuando lo atacan
    private bool enCooldownEsquive = false;

    private bool mirandoDerecha = true;

    void Start()
    {
      
        limiteIzquierdo = transform.position.x - distanciaIzquierda;
        limiteDerecho = transform.position.x + distanciaDerecha;

        // 2. Le decimos que empiece caminando hacia la derecha
        objetivoActualX = limiteDerecho;
        velocidadActual = velocidadCaminar;
    }

    void Update()
    {
        // Si está muerto o en medio de un ataque/esquive, no calculamos nada más
        if (estadoActual == Estado.Muerto || estadoActual == Estado.Atacando || estadoActual == Estado.Esquivando || estadoActual == Estado.RecibiendoDano) return;

        // Calculamos a qué distancia está Henry
        float distanciaAHenry = Vector2.Distance(transform.position, jugador.position);

        // --- EL CEREBRO TOMANDO DECISIONES ---
        // (Ese if malogrado que no tenía llaves ya lo volamos de aquí)
        switch (estadoActual)
        {
            case Estado.Patrullando:
                ComportamientoPatrulla(distanciaAHenry);
                break;
            case Estado.Persiguiendo:
                ComportamientoPersecucion(distanciaAHenry);
                break;
        }
    }

    // --- 1. ESTADO: PATRULLA ---
    void ComportamientoPatrulla(float distanciaAHenry)
    {
        anim.SetBool("Caminando", true);
        anim.SetBool("Corriendo", false);

        float direccionX = Mathf.Sign(objetivoActualX - transform.position.x);
        rb.linearVelocity = new Vector2(direccionX * velocidadCaminar, rb.linearVelocity.y);

        // Lo hacemos mirar hacia donde camina
        VoltearHacia(objetivoActualX);

        // Si ya lleg� a su l�mite (con un margen de error chiquito para que no tiemble)
        if (Mathf.Abs(transform.position.x - objetivoActualX) < 0.5f)
        {
            // Cambiamos el objetivo al lado contrario
            objetivoActualX = (objetivoActualX == limiteDerecho) ? limiteIzquierdo : limiteDerecho;
        }

        // Si Henry entra en su rango, lo corretea
        if (distanciaAHenry <= rangoVision)
        {
            DespertarYPerseguir();
        }
    }

    // --- 2. ESTADO: PERSECUCI�N ---
    void ComportamientoPersecucion(float distanciaAHenry)
    {
        Debug.Log("Persiguiendo... Distancia: " + distanciaAHenry + " | Rango requerido: " + rangoAtaque);
        // Si Henry se aleja mucho, el esqueleto se aburre y vuelve a patrullar
        if (distanciaAHenry > rangoVision * 1.5f)
        {
            estadoActual = Estado.Patrullando;
            return;
        }

        // --- LA ÚNICA CONDICIÓN DE ATAQUE ---
        if (distanciaAHenry <= rangoAtaque)
        {
            Debug.Log("¡Henry está en la mira! Frenando el esqueleto...");
            // Frena en seco porque ya lo tiene en la mira
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("Corriendo", false);
            anim.SetBool("Caminando", false);
            Debug.Log("Tiempo actual: " + Time.time + " | Tiempo para poder atacar: " + (ultimoAtaque + tiempoEntreAtaques));
            // Revisa si ya cargó el cooldown del machetazo
            if (Time.time >= ultimoAtaque + tiempoEntreAtaques)
            {
                Debug.Log("¡El esqueleto lanza su ataque!");
                StartCoroutine(RutinaAtaque());
            }
            return; // Cortamos aquí para que no siga caminando
        }

        // Persecución pura y dura
        Vector2 direccion = (jugador.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direccion.x * velocidadActual, rb.linearVelocity.y);
        VoltearHacia(jugador.position.x);
    }

    // --- EL DADO DE LA SUERTE (Caminar o Correr) ---
    void DespertarYPerseguir()
    {
        estadoActual = Estado.Persiguiendo;

        // Tiramos una moneda al aire (0.0 a 1.0). Si es mayor a 0.5, �corre!
        decidioCorrer = (Random.value > 0.5f);

        if (decidioCorrer)
        {
            velocidadActual = velocidadCorrer;
            anim.SetBool("Corriendo", true);
            anim.SetBool("Caminando", false);
        }
        else
        {
            velocidadActual = velocidadCaminar;
            anim.SetBool("Caminando", true);
            anim.SetBool("Corriendo", false);
        }
    }

    // --- 3. ESTADO: ATAQUE ---
    IEnumerator RutinaAtaque()
    {
        estadoActual = Estado.Atacando;
        ultimoAtaque = Time.time;

        // Frenamos por si acaso
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        // Disparamos la animación del esqueleto
        anim.SetTrigger("Atacar");

        // Retraso de 0.4 seg (ajústalo según tu animación para que el daño salga en el frame correcto)
        yield return new WaitForSeconds(0.4f);

        // --- EL RADAR DE DAÑO ---
        if (puntoAtaqueEnemigo != null)
        {
            Collider2D[] golpeados = Physics2D.OverlapCircleAll(puntoAtaqueEnemigo.position, radioAtaqueEnemigo);

            foreach (Collider2D objetivo in golpeados)
            {
                // Si le pegamos a algo que tenga el script de Henry, le bajamos la vida
                ControladorDeJugador henryScript = objetivo.GetComponentInParent<ControladorDeJugador>();
                if (henryScript != null)
                {
                    henryScript.RecibirDanoJugador(danoAtaque, this.transform);
                }
            }
        }

        // Esperamos lo que quede de la animación de ataque (ej. 0.6 segundos más)
        yield return new WaitForSeconds(0.6f);

        // Termina el golpe, volvemos a evaluar si perseguir o seguir pegando
        DespertarYPerseguir();
    }

    // --- 4. ESTADO: ESQUIVE (Salto t�ctico) ---
    // ESTA FUNCI�N LA LLAMAR� EL SCRIPT DE HENRY CUANDO INTENTE PEGARLE


    IEnumerator RutinaSaltoEsquive()
    {
        estadoActual = Estado.Esquivando;
        enCooldownEsquive = true;

        anim.SetTrigger("Esquivar");

        // Salta hacia ATR�S (direcci�n opuesta a donde est� mirando)
        float direccionSalto = mirandoDerecha ? -1f : 1f;
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(direccionSalto * fuerzaSaltoX, fuerzaSaltoY), ForceMode2D.Impulse);

        // Esperamos a que caiga al piso (aprox 0.8 seg, ajusta seg�n tu gravedad)
        yield return new WaitForSeconds(0.8f);

        estadoActual = Estado.Persiguiendo;
        DespertarYPerseguir();
        // Cooldown para que no se pase todo el combate saltando como rana
        yield return new WaitForSeconds(3f);
        enCooldownEsquive = false;
    }

    // --- MUERTE ---
    public void Morir()
    {
        if (estadoActual == Estado.Muerto) return;
        estadoActual = Estado.Muerto;

        // Arrancamos la película de la muerte
        StartCoroutine(RutinaMuerte());
    }
    IEnumerator RutinaMuerte()
    {

        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);


        anim.SetTrigger("Morir");


        if (colisionador != null)
        {

            colisionador.size = new Vector2(colisionador.size.x, 0.1f);


            colisionador.size = new Vector2(colisionador.size.y, 0.1f);
            Collider2D colliderHenry = jugador.GetComponentInChildren<Collider2D>();

            if (colliderHenry != null)
            {
                // Le decimos al motor de físicas que ignoren los choques entre ellos
                Physics2D.IgnoreCollision(colisionador, colliderHenry, true);
            }
        }
        yield return new WaitForSeconds(30f);


        if (colisionador != null) colisionador.enabled = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void VoltearHacia(float posicionObjetivoX)
    {
        if (posicionObjetivoX > transform.position.x && !mirandoDerecha)
        {
            Girar();
        }
        else if (posicionObjetivoX < transform.position.x && mirandoDerecha)
        {
            Girar();
        }
    }
    IEnumerator RutinaHitStun()
    {
        estadoActual = Estado.RecibiendoDano;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;

            // Calculamos la dirección del empujón basándonos en dónde está Henry
            float direccionEmpujon = (transform.position.x > jugador.position.x) ? 1f : -1f;

            // Aplicamos una fuerza física de impulso (Salto hacia atrás)
            rb.AddForce(new Vector2(direccionEmpujon * fuerzaRetrocesoX, fuerzaRetrocesoY), ForceMode2D.Impulse);
        }

        //(PARPADEO ROJO) ---
        if (spriteRendererEnemigo != null)
        {
            anim.SetTrigger("Daño"); // Disparamos tu animación

            // Pintamos al esqueleto de rojo
            spriteRendererEnemigo.color = colorDano;

            // Esperamos un instante muy cortito (el flash)
            yield return new WaitForSeconds(duracionFlash);

            spriteRendererEnemigo.color = Color.white;
        }

        float tiempoRestanteStun = 0.4f - duracionFlash;
        if (tiempoRestanteStun > 0)
        {
            yield return new WaitForSeconds(tiempoRestanteStun);
        }

        // --- 4. VOLVER A LA CARGA ---
        DespertarYPerseguir();
    }
    public void RecibirDano(int cantidadDeDano)
    {
        if (estadoActual == Estado.Muerto || estadoActual == Estado.Esquivando) return;
        if (Random.value <= probabilidadEsquive && !enCooldownEsquive)
        {
            Debug.Log("¡Fua! El esqueleto esquivó el ataque, daño anulado");
            StartCoroutine(RutinaSaltoEsquive());
            return; // Cortamos la función aquí para que NO pierda ni un punto de vida
        }
        vida -= cantidadDeDano;
        Debug.Log("¡Ay! El esqueleto recibió " + cantidadDeDano + " de daño. Vida restante: " + vida);

        if (vida <= 0)
        {
            Morir();
            return; // Cortamos la función aquí para que no haga nada más
        }
        StartCoroutine(RutinaHitStun());
    }
    void Girar()
    {
        mirandoDerecha = !mirandoDerecha;
        Vector3 escala = transform.localScale;
        escala.x *= -1;
        transform.localScale = escala;
    }

    void OnDrawGizmosSelected()
    {
        // Línea de patrulla
        Gizmos.color = Color.green;
        Vector3 inicio = Application.isPlaying ? new Vector3(limiteIzquierdo, transform.position.y, 0) : transform.position - new Vector3(distanciaIzquierda, 0, 0);
        Vector3 fin = Application.isPlaying ? new Vector3(limiteDerecho, transform.position.y, 0) : transform.position + new Vector3(distanciaDerecha, 0, 0);
        Gizmos.DrawLine(inicio, fin);
        Gizmos.DrawWireSphere(inicio, 0.3f);
        Gizmos.DrawWireSphere(fin, 0.3f);

        // Rango de Visión (Rojo)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoVision);

        // --- NUEVO: Rango para Atacar (Naranja) ---
        Gizmos.color = new Color(1f, 0.5f, 0f); // Naranja
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);

        // --- NUEVO: Círculo de Daño de la Espada (Amarillo) ---
        if (puntoAtaqueEnemigo != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(puntoAtaqueEnemigo.position, radioAtaqueEnemigo);
        }
    }
}
