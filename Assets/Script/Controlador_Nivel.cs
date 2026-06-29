using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Controlador_Nivel : MonoBehaviour
{
    // Esta línea mágica permite que cualquier script acceda a este gestor fácilmente
    public static Controlador_Nivel instancia;

    [Header("Condiciones del Jefe")]
    public int muertesParaElJefe = 10;
    private int enemigosMuertosActuales = 0;

    [Header("Referencias de Cámara")]
    public MonoBehaviour scriptCamara;

    [Header("Ajustes del Lanzamiento")]
    public Vector2 fuerzaLanzamiento = new Vector2(-15f, 8f); 
    public float tiempoLevantarse = 1f;
    private bool impactoDashRegistrado = false;


    public ControladorDeJugador scriptMovimientoHenry;
    public TMP_Text textocontador2;
    [Header("Actores Cinemática")]
    public GameObject jefeFase1; // El demonio (apagado al inicio)
    public Transform henry; // Arrastra a tu jugador aquí
    [Header("UI Cinemática")]
    public GameObject panelNegro;
    public GameObject panelFlash;
    public GameObject panelDialogos;
    public TMP_Text textoDialogo;
    [Header("Efecto de Texto")]
    public float velocidadEscritura = 0.03f; // Mientras más bajo el número, más rápido escribe, causa
    private Coroutine corrutinaTexto;
    [Header("UI Dash Cinemático")]
    public GameObject panelFondoOscuro;
    public GameObject contenedorAvisoDash;

    public GameObject retratoDemonio;
    public GameObject retratoHenry;

    [Header("Ajustes Cinemática")]
    public float tiempoFade = 1f;
    public float distanciaAparicion = 12f; 
    public float distanciaCaraACara = 5f;
    public float velocidadCaminarJefe = 2f;
    public float fuerzaTemblorCamara = 0.2f;
    [Header("Diálogos Separados")]
    private string[] frasesFase1 = {
        "Demonio: ¿Tú eres el miserable que está destruyendo a mis siervos?",
        "Henry: ¿Quién eres tú, ¿qué ha pasado aquí?",
        "Demonio: Eso no importa, ¡morirás ahora!"
    };
    [Header("Diálogos Fase 2")]
    private string[] frasesFase2_Ciego = {
        "Henry: ¡Demonios! ¿Qué es eso?",
        "Henry: ¡No veo nada!"
    };
    private string[] frasesFase2_Demonio = {
        "Demonio: Eres un peligro para el nuevo reino de mi señor, esto se acaba ahora."
    };

    private string[] frasesFase2_Henry = {
        "Henry: Los días de tu señor están contados."
    };
    [Header("Referencias Fase 2")]
    public GameObject prefabFase2;
    private string[] frasesActivas;
    private int indiceDialogo = 0;
    private bool enDialogo = false;
    void Awake()
    {
        if (instancia == null)
        {
            instancia = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        // Si estamos en medio del diálogo y el jugador hace clic o presiona Enter
        if (enDialogo && panelDialogos.activeSelf)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))
            {
                AvanzarDialogo();
            }
        }
    }

    public void RegistrarMuerteEnemigo()
    {
        enemigosMuertosActuales++;

        if (textocontador2 != null)
            textocontador2.text = "" + enemigosMuertosActuales;

        if (enemigosMuertosActuales == muertesParaElJefe)
        {
            StartCoroutine(RutinaIntroJefe());
        }
    }

    IEnumerator RutinaIntroJefe()
    {
        
        if (scriptCamara != null) scriptCamara.enabled = false; // 👇 NUEVO

        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = false;

        Rigidbody2D rbHenry = henry.GetComponent<Rigidbody2D>();
        if (rbHenry != null) rbHenry.linearVelocity = Vector2.zero;

        Animator animHenry = henry.GetComponentInChildren<Animator>();
        if (animHenry != null)
        {
            animHenry.SetBool("Caminando", false);
            animHenry.SetFloat("Speed", 0f); // Ajustado a tu parámetro
        }

        panelNegro.SetActive(true);
        float tiempoPasado = 0f;
        while (tiempoPasado < tiempoFade)
        {
            tiempoPasado += Time.deltaTime;
            CambiarAlphaTelon(Mathf.Lerp(0f, 1f, tiempoPasado / tiempoFade));
            yield return null;
        }
        CambiarAlphaTelon(1f);

        // Posicionamos al jefe
        Vector3 posicionInicio = henry.position + new Vector3(distanciaAparicion, 0, 0);
        Vector3 posicionCaraACara = henry.position + new Vector3(distanciaCaraACara, 0, 0);
        jefeFase1.transform.position = posicionInicio;
        jefeFase1.SetActive(true);

        // 3. DESAPARECE EL TELÓN

        BOSS_LVL1 iaJefeTemp = jefeFase1.GetComponent<BOSS_LVL1>();
        if (iaJefeTemp != null) iaJefeTemp.enabled = false;

        // 4. CAMINATA DEL JEFE
        Vector3 posOriginalCamara = Camera.main.transform.position;
        Animator animJefe = jefeFase1.GetComponent<Animator>();

        if (animJefe != null) animJefe.SetBool("Caminando", true);

        // Lo empezamos en 0.40f para que el primer temblor sea inmediato
        float cronometroPasos = 0.40f;

        while (Mathf.Abs(jefeFase1.transform.position.x - posicionCaraACara.x) > 0.1f)
        {
            Vector3 destinoHorizontal = new Vector3(posicionCaraACara.x, jefeFase1.transform.position.y, jefeFase1.transform.position.z);
            jefeFase1.transform.position = Vector3.MoveTowards(jefeFase1.transform.position, destinoHorizontal, velocidadCaminarJefe * Time.deltaTime);

            cronometroPasos += Time.deltaTime;

            if (cronometroPasos >= 0.40f)
            {
                StartCoroutine(GolpeDeCamara(posOriginalCamara));
                cronometroPasos = 0f;
            }
            yield return null;
        }

        if (animJefe != null) animJefe.SetBool("Caminando", false);
        Camera.main.transform.position = posOriginalCamara;

        // 5. ¡EMPIEZA EL CAREO! 
        frasesActivas = frasesFase1;
        panelDialogos.SetActive(true);
        textoDialogo.gameObject.SetActive(true); // ¡CLAVE para que el texto no se quede invisible!
        indiceDialogo = 0;
        enDialogo = true;
        ActualizarPantallaDialogo();
    }
    void CambiarAlphaTelon(float alfa)
    {
        if (panelNegro == null) return;

        // Intenta buscar si es un componente Image (UI)
        UnityEngine.UI.Image img = panelNegro.GetComponent<UnityEngine.UI.Image>();
        if (img != null) { Color c = img.color; c.a = alfa; img.color = c; return; }

        // Intenta buscar si es un SpriteRenderer (En el mapa 2D)
        SpriteRenderer sr = panelNegro.GetComponent<SpriteRenderer>();
        if (sr != null) { Color c = sr.color; c.a = alfa; sr.color = c; return; }

        // Intenta buscar si usa CanvasGroup
        CanvasGroup cg = panelNegro.GetComponent<CanvasGroup>();
        if (cg != null) { cg.alpha = alfa; return; }
    }
    IEnumerator GolpeDeCamara(Vector3 posBase)
    {
        Camera.main.transform.position = posBase + (Vector3)Random.insideUnitCircle * fuerzaTemblorCamara;
        yield return new WaitForSeconds(0.05f);
        Camera.main.transform.position = posBase;
    }
    void AvanzarDialogo()
    {
        indiceDialogo++;

        if (indiceDialogo < frasesActivas.Length)
        {
            ActualizarPantallaDialogo();
        }
        else
        {
            // Apagamos la UI de diálogo
            panelDialogos.SetActive(false);
            textoDialogo.text = "";
            textoDialogo.gameObject.SetActive(false);
            retratoDemonio.SetActive(false);
            retratoHenry.SetActive(false);
            enDialogo = false;

            // Si estábamos en el diálogo 1, lanzamos la transición a la Pelea 1
            if (frasesActivas == frasesFase1)
            {
                StartCoroutine(RutinaTransicionPelea());
            }
            // Si es la Fase 2, la corrutina principal de Fase 2 ya está esperando y seguirá sola
        }
    }
    public void IniciarCinematicaFase2(Transform transformJefeViejo, GameObject jefeViejoObj)
    {
        StartCoroutine(RutinaFlashYDialogo(transformJefeViejo, jefeViejoObj));
    }
    IEnumerator RutinaFlashYDialogo(Transform transformJefeViejo, GameObject jefeViejoObj)
    {
        if (scriptCamara != null) scriptCamara.enabled = false;
        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = false;
        yield return new WaitForSeconds(2.5f);
        
        // 2. Aparece el brillo cegador (Pantalla Blanca)
        panelNegro.SetActive(true);
        CambiarColorTelon(new Color(1f, 1f, 1f, 0f)); // Blanco transparente

        panelFlash.SetActive(true);
        float tiempoPasado = 0f;
        while (tiempoPasado < tiempoFade)
        {
            tiempoPasado += Time.deltaTime;
            CambiarAlphaFlash(Mathf.Lerp(0f, 1f, tiempoPasado / tiempoFade));
            yield return null;
        }
        CambiarAlphaFlash(1f);

        // 3. Henry habla ciego en la luz
        frasesActivas = frasesFase2_Ciego;
        panelDialogos.SetActive(true);
        textoDialogo.gameObject.SetActive(true);
        indiceDialogo = 0;
        enDialogo = true;
        ActualizarPantallaDialogo();

        // 4. Pausamos TODO el código hasta que Henry termine de hablar
        yield return new WaitUntil(() => !enDialogo);

        // 5. ¡Cambiazo! Destruimos al jefe 1 y nace el jefe 2
        Vector3 posJefe = transformJefeViejo.position;
        posJefe.z = 0f;
        float distanciaAlejamiento = 6f;
        posJefe.x += distanciaAlejamiento;
        Destroy(jefeViejoObj);

        GameObject nuevoJefe = null;
        if (prefabFase2 != null)
        {
            nuevoJefe = Instantiate(prefabFase2, posJefe, Quaternion.identity);
            nuevoJefe.SetActive(true);

        }

        // 6. El brillo baja a la normalidad
        tiempoPasado = 0f;
        while (tiempoPasado < tiempoFade)
        {
            tiempoPasado += Time.deltaTime;
            CambiarAlphaTelon(Mathf.Lerp(1f, 0f, tiempoPasado / tiempoFade));
            yield return null;
        }
        CambiarAlphaFlash(0f);
        panelFlash.SetActive(false);

        // 7. La cámara apunta al nuevo jefe
        Vector3 posOriginalCamara = Camera.main.transform.position; // Guardamos dónde estaba Henry
        Vector3 posDestinoCamara = posOriginalCamara; // Lo iniciamos por si las moscas

        if (nuevoJefe != null)
        {
            posDestinoCamara = new Vector3(nuevoJefe.transform.position.x, nuevoJefe.transform.position.y + 2f, posOriginalCamara.z);

            tiempoPasado = 0f;
            while (tiempoPasado < 1f)
            {
                tiempoPasado += Time.deltaTime;
                Camera.main.transform.position = Vector3.Lerp(posOriginalCamara, posDestinoCamara, tiempoPasado / 1f);
                yield return null;
            }
        }
        yield return new WaitForSeconds(1.5f);

        frasesActivas = frasesFase2_Demonio;
        panelDialogos.SetActive(true);
        textoDialogo.gameObject.SetActive(true);
        indiceDialogo = 0;
        enDialogo = true;
        ActualizarPantallaDialogo();
        yield return new WaitUntil(() => !enDialogo);

        // 9. LA CÁMARA VUELVE A HENRY
        tiempoPasado = 0f;
        while (tiempoPasado < 1f)
        {
            tiempoPasado += Time.deltaTime;
            // ¡Magia! Ahora usamos el Lerp al revés, del Jefe hacia la posOriginal
            Camera.main.transform.position = Vector3.Lerp(posDestinoCamara, posOriginalCamara, tiempoPasado / 1f);
            yield return null;
        }
        Camera.main.transform.position = posOriginalCamara;

        frasesActivas = frasesFase2_Henry;
        panelDialogos.SetActive(true);
        textoDialogo.gameObject.SetActive(true);
        indiceDialogo = 0;
        enDialogo = true;
        ActualizarPantallaDialogo();


        yield return new WaitUntil(() => !enDialogo);

        float tamanoOriginalCamara = Camera.main.orthographicSize;
        float tamanoZoom = tamanoOriginalCamara - 1.5f; // Le restamos para que se acerque (ajusta este número si quieres más o menos zoom)

        tiempoPasado = 0f;
        float tiempoZoom = 0.5f; // Medio segundo de zoom dramático

        while (tiempoPasado < tiempoZoom)
        {
            tiempoPasado += Time.deltaTime;
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, new Vector3(henry.position.x, henry.position.y -1.0f, Camera.main.transform.position.z), tiempoPasado / tiempoZoom);
            Camera.main.orthographicSize = Mathf.Lerp(tamanoOriginalCamara, tamanoZoom, tiempoPasado / tiempoZoom);
            yield return null;
        }
        Camera.main.orthographicSize = tamanoZoom;

        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = false;
        if (panelFondoOscuro != null) panelFondoOscuro.SetActive(true);
        if (contenedorAvisoDash != null) contenedorAvisoDash.SetActive(true);
        bool esperandoDash = true;
        while (esperandoDash)
        {

            if (Input.GetKey(KeyCode.D) && Input.GetKey(KeyCode.LeftControl))
            {
                esperandoDash = false;
            }
            yield return null;
        }
        if (panelFondoOscuro != null) panelFondoOscuro.SetActive(false);
        if (contenedorAvisoDash != null) contenedorAvisoDash.SetActive(false);
        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = true;

        // 13. ¡ZOOM OUT RÁPIDO Y ARRANCA EL DASH!
        tiempoPasado = 0f;
        float tiempoZoomOut = 0.2f; // El zoom out lo hacemos más rápido para dar sensación de velocidad
        while (tiempoPasado < tiempoZoomOut)
        {
            tiempoPasado += Time.deltaTime;
            Camera.main.orthographicSize = Mathf.Lerp(tamanoZoom, tamanoOriginalCamara, tiempoPasado / tiempoZoomOut);
            yield return null;
        }
        Camera.main.orthographicSize = tamanoOriginalCamara;
        if (scriptCamara != null) scriptCamara.enabled = true;
        impactoDashRegistrado = false; // Reseteamos por seguridad
        yield return new WaitUntil(() => impactoDashRegistrado);

        // 🎬 ¡PUM! GOLPE CONECTADO. AQUÍ DESACTIVAMOS A HENRY PARA LA ILUSIÓN
        Debug.Log("💥 ¡Impacto detectado! Desaparece Henry real y el jefe toma el control.");
        if (scriptMovimientoHenry != null)
        {

            scriptMovimientoHenry.enabled = false;       // Y lo apagamos
        }
        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = false;
        scriptMovimientoHenry.StopAllCoroutines();
        if (henry != null) henry.gameObject.SetActive(false); 
        // El jefe arranca su animación donde ya tiene a Henry dibujado en el cuello
        Animator animJefe2 = nuevoJefe.GetComponent<Animator>();
        if (animJefe2 != null)
        {
            animJefe2.SetTrigger("AgarreCinematico");
        }
    }
    void CambiarAlphaFlash(float alfa)
    {
        if (panelFlash == null) return;

        UnityEngine.UI.Image img = panelFlash.GetComponent<UnityEngine.UI.Image>();
        if (img != null) { Color c = img.color; c.a = alfa; img.color = c; return; }

        CanvasGroup cg = panelFlash.GetComponent<CanvasGroup>();
        if (cg != null) { cg.alpha = alfa; return; }
    }
    void CambiarColorTelon(Color nuevoColor)
    {
        if (panelNegro == null) return;
        UnityEngine.UI.Image img = panelNegro.GetComponent<UnityEngine.UI.Image>();
        if (img != null) { img.color = nuevoColor; return; }
        SpriteRenderer sr = panelNegro.GetComponent<SpriteRenderer>();
        if (sr != null) { sr.color = nuevoColor; return; }
    }
    IEnumerator RutinaTransicionPelea()
    {
        enDialogo = false;

        panelDialogos.SetActive(false);
        textoDialogo.text = "";
        textoDialogo.gameObject.SetActive(false);
        retratoDemonio.SetActive(false);
        retratoHenry.SetActive(false);

        // 2. APARECE EL TELÓN NEGRO (Corte de cámara)
        panelNegro.SetActive(true);
        float tiempoPasado = 0f;
        if (scriptCamara != null) scriptCamara.enabled = true;
        while (tiempoPasado < tiempoFade)
        {
            tiempoPasado += Time.deltaTime;
            CambiarAlphaTelon(Mathf.Lerp(0f, 1f, tiempoPasado / tiempoFade));
            yield return null;
        }
        CambiarAlphaTelon(1f);
        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = true;
        tiempoPasado = 0f;
        while (tiempoPasado < tiempoFade)
        {
            tiempoPasado += Time.deltaTime;
            CambiarAlphaTelon(Mathf.Lerp(1f, 0f, tiempoPasado / tiempoFade));
            yield return null;
        }
        CambiarAlphaTelon(0f);
        panelNegro.SetActive(false);


        BOSS_LVL1 iaJefe = jefeFase1.GetComponent<BOSS_LVL1>();
        if (iaJefe != null) iaJefe.enabled = true;

        Debug.Log("⚔️ ¡QUE ARRANQUE LA PELEA!");
    }

    void ActualizarPantallaDialogo()
    {

        if (corrutinaTexto != null)
        {
            StopCoroutine(corrutinaTexto);
        }


        corrutinaTexto = StartCoroutine(EscribirTextoLetraPorLetra(frasesActivas[indiceDialogo]));

        if (frasesActivas[indiceDialogo].StartsWith("Henry"))
        {
            retratoDemonio.SetActive(false);
            retratoHenry.SetActive(true);
        }
        else if (frasesActivas[indiceDialogo].StartsWith("Demonio"))
        {
            retratoDemonio.SetActive(true);
            retratoHenry.SetActive(false);
        }
    }
    IEnumerator EscribirTextoLetraPorLetra(string texto)
    {
        textoDialogo.text = ""; 


        foreach (char letra in texto.ToCharArray())
        {
            textoDialogo.text += letra;
            yield return new WaitForSeconds(velocidadEscritura);
        }
    }

    public void EjecutarLanzamientoHenry(Transform manoJefe)
    {
        StartCoroutine(RutinaVueloYAterrizaje(manoJefe));
    }

    IEnumerator RutinaVueloYAterrizaje(Transform manoJefe)
    {


        // 1. Aparecemos al Henry real
        henry.position = manoJefe.position;
        henry.gameObject.SetActive(true);

        Collider2D colHenry = henry.GetComponent<Collider2D>();
        if (colHenry != null) colHenry.enabled = false;
 
     
        // 2. Aplicamos la animación (Volar + Levantarse) y la fuerza física
        Animator animHenry = henry.GetComponentInChildren<Animator>();
        Rigidbody2D rbHenry = henry.GetComponent<Rigidbody2D>();
        rbHenry.linearVelocity = Vector2.zero;


        if (rbHenry != null)
        {   
            animHenry.SetTrigger("Volar");
            rbHenry.bodyType = RigidbodyType2D.Dynamic;
            rbHenry.linearVelocity = new Vector2(fuerzaLanzamiento.x, fuerzaLanzamiento.y);
            yield return new WaitForSeconds(0.1f);
            if (colHenry != null) colHenry.enabled = true;
            StartCoroutine(DeslizamientoProgresivo(rbHenry));
        }


        // Ya no esperamos por código. ¡La banderita hará el resto de la chamba!
        yield return null;
    }

    IEnumerator DeslizamientoProgresivo(Rigidbody2D rb)
    {

        yield return new WaitUntil(() => rb.linearVelocity.y < 0f);


        yield return new WaitUntil(() => Mathf.Abs(rb.linearVelocity.y) < 0.05f);

        Debug.Log("🥾 ¡Henry tocó el piso, arranca el resbalón!");

        // 3. Freno suave y progresivo
        float tiempoFrenado = 0.9f; 
        float tiempoPasado = 0f;
        float velocidadXInicial = rb.linearVelocity.x; 

        while (tiempoPasado < tiempoFrenado)
        {
            tiempoPasado += Time.deltaTime;

            float nuevaVelocidadX = Mathf.Lerp(velocidadXInicial, 0f, tiempoPasado / tiempoFrenado);

            rb.linearVelocity = new Vector2(nuevaVelocidadX, rb.linearVelocity.y);
            yield return null;
        }


        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }

    public void TerminarCinematicaYArrancarPelea()
    {
        // 1. Le devolvemos el control al jugador
        if (scriptMovimientoHenry != null) scriptMovimientoHenry.enabled = true;
        if (scriptMovimientoHenry != null)
        {
            scriptMovimientoHenry.enabled = true;
        }

        // 2. Prendemos el cerebro del jefe 2
        //prefabFase2 iaJefe2 = FindObjectOfType<BOSS_LVL2>();
        //if (iaJefe2 != null) iaJefe2.enabled = true;

        Debug.Log("⚔️ ¡HENRY SE PARÓ, QUE ARRANQUE LA MECHA!");
    }
    public void RegistrarImpactoDash()
    {
        impactoDashRegistrado = true;
    }

}