using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cinematica_Inicial : MonoBehaviour
{   
    [Header("Controles y Físicas del Jugador")]
    public PlayerInput inputJugador; // Apaga TODOS los botones de golpe
    public Rigidbody2D rbHenry;

    [Header("UI de Juego (Ocultar al inicio)")]
    public CanvasGroup contenedorUIJuego;

    [Header("Cámara")]
    public Cámara scriptCamara;
    public float duracionTemblor = 0.4f;
    public float fuerzaTemblor = 0.3f;

    [Header("Sistema de Diálogos")]
    public Dialogo scriptDialogo;
    [TextArea] public string[] mensajesIntro;


    [Header("Los 3 Actores (Animators)")]
    public Animator animHenry;
    public Animator animEfecto1;
    public Animator animEfecto2;

    [Header("Los Dibujos (Sprite Renderers)")]
    public SpriteRenderer spriteHenry;
    public SpriteRenderer spriteEfecto1;
    public SpriteRenderer spriteEfecto2;


    [Header("Tiempos (En Segundos)")]
    public float tiempoEsperaInicial = 1.5f;
    public float tiempoEntreAnimaciones = 1f;
    public float tiempoParaLevantarse = 1.5f; // Ajusta esto según lo que dure tu animación
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   


        if (inputJugador != null) inputJugador.DeactivateInput();
        if (rbHenry != null)
        {
            rbHenry.linearVelocity = Vector2.zero;
            rbHenry.bodyType = RigidbodyType2D.Kinematic;
        if (spriteHenry != null) spriteHenry.enabled = false;
        if (spriteEfecto1 != null) spriteEfecto1.enabled = false;
        if (spriteEfecto2 != null) spriteEfecto2.enabled = false;
        // 2. Arrancamos el cronómetro de la película
        StartCoroutine(EjecutarIntroSecuencial());
    }

    // Update is called once per frame
    IEnumerator EjecutarIntroSecuencial()
    {
        // A) Los 2 segundos de pantalla sola...
        yield return new WaitForSeconds(tiempoEsperaInicial);

        // B) Aparece el EFECTO 1 y arranca su animación
        if (spriteEfecto1 != null) spriteEfecto1.enabled = true;
        if (animEfecto1 != null) animEfecto1.SetTrigger("Iniciar");

        StartCoroutine(EsperarYTemblar());


            // C) Esperamos que el efecto 1 haga su chamba (ej. que caiga el rayo)
        yield return new WaitForSeconds(tiempoEntreAnimaciones);

        // D) Ahora sí, aparecen HENRY y el EFECTO 2 juntos

        if (spriteHenry != null) spriteHenry.enabled = true;
        if (animHenry != null) animHenry.SetTrigger("Iniciar");

        if (spriteEfecto2 != null) spriteEfecto2.enabled = true;
        if (animEfecto2 != null) animEfecto2.SetTrigger("Iniciar");

        // E) Esperamos a que Henry termine de pararse
        yield return new WaitForSeconds(tiempoParaLevantarse);

        if (spriteEfecto1 != null) spriteEfecto1.gameObject.SetActive(false);
        if (spriteEfecto2 != null) spriteEfecto2.gameObject.SetActive(false);
        if (scriptDialogo != null && mensajesIntro.Length > 0)
        {

            yield return StartCoroutine(scriptDialogo.EscribirMensajes(mensajesIntro));

            scriptDialogo.OcultarDialogo();
        }
            if (contenedorUIJuego != null)
            {
                contenedorUIJuego.alpha = 1;
                contenedorUIJuego.blocksRaycasts = true;
            }
            // F) ¡Fuego! Devolvemos los controles al jugador
            rbHenry.bodyType = RigidbodyType2D.Dynamic;
            if (inputJugador != null) inputJugador.ActivateInput();
        }
        IEnumerator EsperarYTemblar()
        {
            // 1. Esperamos los 0.4 segundos exactos
            yield return new WaitForSeconds(0.4f);

            // 2. Revisamos si pusiste la cámara en el Inspector
            if (scriptCamara != null)
            {
                StartCoroutine(scriptCamara.Agitar(duracionTemblor, fuerzaTemblor));
            }
        }
    }

}   
