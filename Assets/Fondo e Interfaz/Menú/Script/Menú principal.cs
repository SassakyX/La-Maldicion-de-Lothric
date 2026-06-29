using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;
using UnityEngine.Video;

public class Menúprincipal : MonoBehaviour
{
    [Header("Elementos de la Interfaz")]
    public CanvasGroup panelNegro;
    public CanvasGroup panelBlanco;
    public CanvasGroup titulo;
    public CanvasGroup contenedorBotones;
    public CanvasGroup textoStart;
    public CanvasGroup TituloTex;
    public VideoPlayer videoIntro;
    public GameObject pantallavideoUI;

    [Header("Música")]
    public AudioSource musicaMenu;

    [Header("Tiempos de Animación")]
    public float tiempoFlashBlanco = 0.1f; // Súper rápido
    public float tiempoPantallaNegra = 1f;
    public float tiempoEntradaMenu = 1f;
    
    private bool esperandoStart = true;
    private bool enTransicion = false; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start ()
    {   
       
        // Estado 0: Arrancamos con todo oscuro y oculto
        panelNegro.alpha = 1;
        panelBlanco.alpha = 0;
        contenedorBotones.alpha = 0;
        textoStart.alpha = 0;
        TituloTex.alpha = 0;
        titulo.alpha = 0;

        panelNegro.blocksRaycasts = true;

        // Iniciamos revelando el logo
        StartCoroutine(EntradaTituloScreen());
    }
    void Update()
    {
        if (esperandoStart && !enTransicion)
        {
            // Matemáticas finas para hacer un efecto de "respiración" en la opacidad
            textoStart.alpha = 0.5f + Mathf.Sin(Time.time * 3f) * 0.5f;

            // --- LA SOLUCIÓN CON EL NUEVO INPUT SYSTEM ---
            bool presionoAlgo = false;

            // Verificamos si tocó alguna tecla del teclado
            if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame)
            {
                presionoAlgo = true;
            }
            // Verificamos si hizo clic con el mouse
            else if (Mouse.current != null && (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame))
            {
                presionoAlgo = true;
            }

            // Si presionó cualquiera de los dos, avanzamos al menú
            if (presionoAlgo)
            {
                StartCoroutine(TransicionAMenu());
            }
        }
    }
    IEnumerator EntradaTituloScreen()
    {
        enTransicion = true;

        // El panel negro desaparece y el título aparece al mismo tiempo
        float t = 0;
        while (t < tiempoPantallaNegra)
        {
            t += Time.deltaTime;
            TituloTex.alpha = t / tiempoPantallaNegra;
            yield return null;
        }
        TituloTex.alpha = 1;
        enTransicion = false; // Listo para recibir el Start
    }
    IEnumerator TransicionAMenu()
    {
        esperandoStart = false;
        enTransicion = true;

        // Apagamos el texto de Start al toque
        textoStart.alpha = 0;
        //el segundo de espera
        yield return new WaitForSeconds(1f);
        // Fundido de entrada para los botones
        float t = 0;
        while (t < tiempoEntradaMenu)
        {
            t += Time.deltaTime;
            float avance = t / tiempoEntradaMenu;

            // Elementos que DESAPARECEN
            TituloTex.alpha = 1f - avance;
            panelNegro.alpha = 1f - avance;

            // Elementos que APARECEN
            titulo.alpha = avance;
            contenedorBotones.alpha = avance;

            yield return null;
        }
        // Aseguramos valores finales limpios
        titulo.alpha = 1;
        panelNegro.alpha = 0;
        TituloTex.alpha = 0;
        contenedorBotones.alpha = 1;

        // Soltamos el bloqueo para que el jugador pueda hacer clic en Jugar
        panelNegro.blocksRaycasts = false;
        enTransicion = false;
    }
    public void Jugar()
    {
        // Reemplaza esto con el nombre exacto de tu escena
        if (!enTransicion) StartCoroutine(EfectoJugar("EscenaInicial"));
    }

    public void Continuar()
    {
        Debug.Log("Cargando partida...");
    }

    public void Salir()
    {
        Debug.Log("Cerrando el juego...");
        Application.Quit();
    }

    IEnumerator EfectoJugar(string nombreEscena)
    {
        enTransicion = true;
        panelNegro.blocksRaycasts = true; // Bloqueamos la pantalla para evitar doble clic

        // 1. Destello Blanco (Sube la opacidad a 1 en milisegundos)
        float t = 0;
        while (t < tiempoFlashBlanco)
        {
            t += Time.deltaTime;
            panelBlanco.alpha = t / tiempoFlashBlanco;
            yield return null;
        }
        panelBlanco.alpha = 1;

        // 2. Fundido a Negro (Prendemos el negro por debajo, y apagamos el blanco suavemente)
        panelNegro.alpha = 1;
        t = 0;
        while (t < tiempoPantallaNegra)
        {
            t += Time.deltaTime;
            panelBlanco.alpha = 1f - (t / tiempoPantallaNegra);
            yield return null;
        }
        panelBlanco.alpha = 0;

        if (musicaMenu != null)
        {
            float volumenOriginal = musicaMenu.volume;
            float tiempoApagado = 0.5f;
            float tii = 0;
            while (tii < tiempoApagado)
            {
                tii += Time.deltaTime;
                musicaMenu.volume = Mathf.Lerp(volumenOriginal, 0f, tii / tiempoApagado);
                yield return null;
            }
            musicaMenu.Stop();
        }
        pantallavideoUI.SetActive(true);
        videoIntro.gameObject.SetActive(true);
        videoIntro.Play();
        yield return new WaitUntil(() => videoIntro.time >= (videoIntro.length - 2.0f));
        float tiempoFundido = 1.0f;
        float ti = 0;
        float volumenInicial = videoIntro.GetDirectAudioVolume(0);
        while (ti < tiempoFundido)
        {
            ti += Time.deltaTime;
            float porcentaje = ti / tiempoFundido;

            // Fundido de Imagen: Subimos el negro mientras baja el video
            panelNegro.alpha = porcentaje;

            // Fundido de Audio: Bajamos el volumen
            videoIntro.SetDirectAudioVolume(0, Mathf.Lerp(volumenInicial, 0f, porcentaje));

            yield return null;
        }

        videoIntro.Stop();
        pantallavideoUI.SetActive(false);
        videoIntro.gameObject.SetActive(false);
        panelNegro.alpha = 1f;
        yield return new WaitForSeconds(2f);
        // 3. Viajamos al nivel
        SceneManager.LoadScene(nombreEscena);
    }
}
