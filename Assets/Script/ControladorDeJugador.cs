using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.UnifiedRayTracing;
using UnityEngine.UI;

public class ControladorDeJugador : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource Audiosource;
    public AudioClip ADash;

    [Header("Interfaz (UI)")]
    public Image barraDeVida;
    public Animator animRostroUI;
    public Image barraDeEnergia;

    [Header("Efectos Visuales")]
    public Cámara camaraJuego;

    [Header("Combate y Daño")]
    public Transform puntoAtaque; // Un objeto vacío frente a Henry
    public float radioAtaque = 0.5f; // El tamaño del espadazo
    public LayerMask capaEnemigos; // Para saber a quién pegarle
    public int danoBasico = 10;
    public int danoDash = 25;

    [Header("Energía")]
    public float energiaMaxima = 100f;
    public float energiaActual;
    public float costoAtaque = 20f;
    public float costoDash = 50f;
    public float costoBloqueoPorImpacto = 20f; // El porrazo de estamina cuando el esqueleto te pega en el escudo
    public float velocidadRegeneracion = 20f;  // Cuánta energía recuperas por segundo
    public float retrasoRegeneracion = 0.8f;   // Tiempo de espera tras gastar energía para que empiece a subir
    private float ultimoGastoEnergia;

    [Header("Salud y Defensa")]
    public int vidaMaxima = 300;
    public int vidaActual;
    public bool cubriendose = false;
    [Range(0f, 1f)] public float reduccionEscudo = 0.75f;
    public bool recibiendoDano = false; // El guachimán del Hit Stun
    public bool esInvencible = false; // I-Frames
    public float fuerzaRetrocesoX = 3f;
    public float fuerzaRetrocesoY = 2f;
    public float tiempoAturdido = 0.4f; // Cuánto tiempo no puede moverse
    public float tiempoInvulnerabilidad = 1f;

    [Header("Configuracion de Movimiento")]
    public float speed = 1f;
    public float runspeed = 4;
    private bool corriendo;
    public float jumpForce = 3f;
    private Vector2 moveInput;
    private bool Movimiento;

    [Header ("Ataque")]
    public int combo = 0;
    private float lastclicktime;
    public float Tiempocombo = 0.8f;

    [Header("VFX")]
    public Animator VFXAnim;


    [Header("Dash")]
    public float fuerzaDash = 20f;
    public float tiempoDash = 0.75f;
    public float cooldown = 1.0f;
    private bool Dash;
    private float ultimodash;


    [Header("Componentes")]
    private Rigidbody2D rb;
    private Animator anim;
    private bool isFacingRight = true;

    [Header("Deteccion de Suelo")]
    public Transform PisoCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;

    void Start()
    {

        energiaActual = energiaMaxima;
        Audiosource = GetComponent<AudioSource>();  
        // Buscamos los componentes al iniciar
        rb = GetComponent<Rigidbody2D>();
        // Buscamos el Animator en el HIJO (nuestro objeto Sprite)
        anim = GetComponentInChildren<Animator>();
        vidaActual = vidaMaxima;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (cubriendose || recibiendoDano)
        {
            moveInput = Vector2.zero;
            Movimiento = false;
            return; // ¡No lee direcciones si te cubres!
        }
        moveInput = context.ReadValue<Vector2>();
        Movimiento = true;
        if (speed == 0.0f)
        {
            Movimiento = false;
        }
    }
    public void OnRun (InputAction.CallbackContext context)
    {
        if (context.started) 
            {
            corriendo = true;
            }
        if (context.canceled)
        {
            corriendo = false;
        }
    }

    public void OnJump (InputAction.CallbackContext context)
    {
        if (Dash || cubriendose || recibiendoDano) return;
        if (context.started && isGrounded)
        {
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
        }
        if (context.canceled && rb.linearVelocity.y > 0)
        {
            // Frenamos un poco la subida multiplicando por 0.5
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
        }
    }

    public void OnDash (InputAction.CallbackContext context)
    {
        if (context.started && !Dash)
        {
            if (energiaActual < costoDash) return;
            if (Time.time >= ultimodash + cooldown)
            {
                energiaActual -= costoDash;
                ultimoGastoEnergia = Time.time;
                StartCoroutine(EjecutarDash());
            }
        }

    }
    private IEnumerator EjecutarDash ()
    {

        Dash = true;
        ultimodash = Time.time;
        float gravedad = rb.gravityScale;
        rb.gravityScale = 3;
        Audiosource.PlayOneShot(ADash);
        anim.SetTrigger("Dash");

        float direccion = isFacingRight ? 1f : -1f;

        float tiempoPasado = 0.0f;

        List<Collider2D> enemigosDaseados = new List<Collider2D>();

        while (tiempoPasado < tiempoDash)
        {
            float velocidadActual = Mathf.Lerp(fuerzaDash, 0f, tiempoPasado / tiempoDash);

            rb.linearVelocity = new Vector2(direccion * velocidadActual, 0f);

            Collider2D[] enemigosGolpeados = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque * 1.5f, capaEnemigos);
            foreach (Collider2D enemigo in enemigosGolpeados)
            {
                // Si todavía no lo hemos chocado en este mismo dash...
                if (!enemigosDaseados.Contains(enemigo))
                {
                    enemigo.GetComponent<Esqueleto_C>()?.RecibirDano(danoDash);
                    enemigosDaseados.Add(enemigo); // Lo anotamos en la lista negra
                }
            }

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        rb.gravityScale = gravedad;
        rb.linearVelocity = Vector2.zero;   
        Dash = false;
    }
    public void OnBlock(InputAction.CallbackContext context)
    {
        // Solo puede cubrirse si está en el piso, no hace dash y no está corriendo
        if (context.started && isGrounded && !Dash && !corriendo)
        {
            cubriendose = true;
            anim.SetBool("Cubriendose", true);
            // Opcional: frenar a Henry cuando levanta el escudo
            moveInput = Vector2.zero;
        }
        else if (context.canceled)
        {
            cubriendose = false;
            anim.SetBool("Cubriendose", false);
        }
    }

    public void OnAttack (InputAction.CallbackContext context)
    {
        if (Dash || cubriendose || !isGrounded || recibiendoDano) return;
        if (energiaActual < costoAtaque) return;
        int danoFinal = danoBasico;
        if (context.started)
        {
            energiaActual -= costoAtaque;
            ultimoGastoEnergia = Time.time;
            if (corriendo)
            {
                Debug.Log("¡Ataque corriendo ejecutado, causa!");
                anim.SetTrigger("Ataque_Corriendo");

                int danoFinalCorriendo = danoBasico + 10;
                StartCoroutine(AplicarDanoConRetraso(0.3f, danoFinalCorriendo));

                return; // Cortamos la función aquí para que no haga el combo normal
            }

            // --- ATAQUE NORMAL (Combos) ---
            float TiempoPulsado = Time.time - lastclicktime;

            if (TiempoPulsado > Tiempocombo)
            {
                combo = 0;
            }

            lastclicktime = Time.time;
            combo++;

            if (combo > 3)
            {
                combo = 1;
            }

            anim.SetTrigger("Atacar");
            anim.SetInteger("Combo", combo);
            if (VFXAnim != null)
            {
                VFXAnim.SetTrigger("Atacar");
                VFXAnim.SetInteger("Combo", combo);
            }

            // Aumenta el daño según el combo
            danoFinal = danoBasico + (combo * 5);

            // LLAMAMOS AL RETRASO EN LUGAR DE HACER DAÑO INSTANTÁNEO
            StartCoroutine(AplicarDanoConRetraso(0.3f, danoFinal));
        }
            


    }
    public void RecibirDanoJugador(int cantidadDeDano, Transform atacante)
    {
        if (Dash || esInvencible || vidaActual <= 0) return;

        if (cubriendose)
        {
            energiaActual -= costoBloqueoPorImpacto;
            ultimoGastoEnergia = Time.time;
            if (energiaActual <= 0)
            {
                energiaActual = 0;
                cubriendose = false;
                anim.SetBool("Cubriendose", false);

                Debug.Log("¡POSTURA ROTA! El golpe del esqueleto superó la estamina de Henry.");
                StartCoroutine(RutinaHitStunHenry(atacante));
                return;
            }
            int danoReducido = Mathf.RoundToInt(cantidadDeDano * (1f - reduccionEscudo));
            vidaActual -= danoReducido;
            Debug.Log("¡Bloqueo! Henry recibe solo " + danoReducido + " de daño. Vida: " + vidaActual);

            // Opcional: Un micro-empujoncito hacia atrás por bloquear un golpe fuerte
            if (rb != null && atacante != null)
            {
                float direccionEmpujon = (transform.position.x > atacante.position.x) ? 1f : -1f;
                rb.AddForce(new Vector2(direccionEmpujon * (fuerzaRetrocesoX * 0.5f), 0), ForceMode2D.Impulse);
            }
        }
        else
        {
            vidaActual -= cantidadDeDano;
            Debug.Log("¡Auch! Henry recibe " + cantidadDeDano + " de daño. Vida: " + vidaActual);

            if (vidaActual > 0)
            {
                StartCoroutine(RutinaHitStunHenry(atacante)); // Arranca la volada
            }
        }

        if (vidaActual <= 0)
        {
            anim.SetTrigger("Morir");
            Debug.Log("F en el chat por Henry. Fin del juego.");
            this.enabled = false;
            // Aquí en el futuro puedes poner la pantalla de Game Over
        }
    
    }
    // --- LA PELÍCULA DEL GOLPE ---
    private IEnumerator RutinaHitStunHenry(Transform atacante)
    {
        recibiendoDano = true;
        esInvencible = true; 

        anim.SetTrigger("Daño");

        if (camaraJuego != null)
        {
            
            camaraJuego.StartCoroutine(camaraJuego.Agitar(0.15f, 0.3f));
        }
        if (animRostroUI != null)
        {
            animRostroUI.SetTrigger("Golpe");
        }

        if (rb != null && atacante != null)
        {
            rb.linearVelocity = Vector2.zero; // Frenamos en seco

         
            float direccionEmpujon = (transform.position.x > atacante.position.x) ? 1f : -1f;

            rb.AddForce(new Vector2(direccionEmpujon * fuerzaRetrocesoX, fuerzaRetrocesoY), ForceMode2D.Impulse);
        }

       
        yield return new WaitForSeconds(tiempoAturdido);

        recibiendoDano = false; 

        yield return new WaitForSeconds(tiempoInvulnerabilidad);

        esInvencible = false; 
    }
    private IEnumerator AplicarDanoConRetraso(float retraso, int danoAplicar)
    {

        yield return new WaitForSeconds(retraso);

        if (puntoAtaque != null)
        {
            Collider2D[] enemigosGolpeados = Physics2D.OverlapCircleAll(puntoAtaque.position, radioAtaque, capaEnemigos);
            foreach (Collider2D enemigo in enemigosGolpeados)
            {
                bool enemigoEstaALaDerecha = enemigo.transform.position.x > transform.position.x;

                // 2. Comparamos con hacia dónde mira Henry
                bool mirandoAlEnemigo = (isFacingRight && enemigoEstaALaDerecha) || (!isFacingRight && !enemigoEstaALaDerecha);

                // 3. ¡Solo le pegamos si lo estamos mirando de frente!
                if (mirandoAlEnemigo)
                {
                    enemigo.GetComponent<Esqueleto_C>()?.RecibirDano(danoAplicar);
                }
            }
        }
    }
    void Update ()
        {
        anim.SetBool("Movimiento", Movimiento);
        anim.SetBool("Corriendo", corriendo);
        anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        anim.SetBool("Salto", isGrounded);
          //anim.SetFloat("Caida", rb.linearVelocity.y);
          Flip();

        if (Time.time >= ultimoGastoEnergia + retrasoRegeneracion && energiaActual < energiaMaxima)
        {
            
            float multiplicadorBloqueo = cubriendose ? 0.2f : 1f;

            energiaActual = Mathf.MoveTowards(energiaActual, energiaMaxima, velocidadRegeneracion * multiplicadorBloqueo * Time.deltaTime);
        }

        // D. El Recorte Suave de la energia
        if (barraDeEnergia != null)
        {
            float porcentajeEnergia = energiaActual / energiaMaxima;
            barraDeEnergia.fillAmount = Mathf.Lerp(barraDeEnergia.fillAmount, porcentajeEnergia, Time.deltaTime * 10f);
        }
        if (barraDeVida != null)
        {
           
            float porcentajeVida = (float)vidaActual / vidaMaxima;

          
            barraDeVida.fillAmount = Mathf.Lerp(barraDeVida.fillAmount, porcentajeVida, Time.deltaTime * 5f);
        }
        ActualizarBarraDeVida();
    }

    void FixedUpdate ()
        {
        if (cubriendose || recibiendoDano)
        {
            moveInput = Vector2.zero;
            Movimiento = false;
            return;
        }
        if (Dash) return;
        if (cubriendose)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }
        float velocidadactual = corriendo ? runspeed : speed;
        rb.linearVelocity = new Vector2(moveInput.x * velocidadactual, rb.linearVelocity.y);
        isGrounded = Physics2D.OverlapCircle(PisoCheck.position, checkRadius, groundLayer);
        }

        void Flip ()
        { 
          if (isFacingRight && moveInput.x < 0f || !isFacingRight && moveInput.x > 0f)
          {
          isFacingRight = !isFacingRight;
          Vector3 localscale = transform.localScale;
          localscale.x *= -1f;
          transform.localScale = localscale;  
          }

        }
    public void ActualizarBarraDeVida()
    {
        if (barraDeVida != null)
        {
            float porcentaje = (float)vidaActual / vidaMaxima;

            // --- 🩻 LÓGICA DE ANIMACIÓN DEL ROSTRO ---
            if (animRostroUI != null)
            {
                // Si la vida baja al 40% o menos, Henry ya está en las últimas
                if (porcentaje <= 0.40f && vidaActual > 0)
                {
                    animRostroUI.SetBool("Herido", true);
                }

                else
                {
                    // Si se cura o está por encima del 40%, vuelve a la normalidad
                    animRostroUI.SetBool("Herido", false);
                }
            }
        }
    }
    void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;

        // Dibujamos el círculo del Ataque Normal en rojo
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque);

        // Dibujamos el círculo gigante del Dash en azul
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(puntoAtaque.position, radioAtaque * 1.5f);
    }
}
