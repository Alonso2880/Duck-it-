using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControladorPato : MonoBehaviour
{
    [Header("Velocidad y aceleracion")]
    public float velocidad = 5f;
    public float aceleracion = 0.5f;
    public float velocidadMaxima = 15f;

    private float velocidadActual;
    private Rigidbody rb;

    [Header("Boost de velocidad inicial")]
    public float duracionBoostLento = 3f;
    public float duracionBoostLento2 = 7f;
    private bool boostLentoActivo = false;
    private Coroutine rutinaBoostLento;
    private Coroutine rutinaBoostLentoRevivir;

    [Header("Salto")]
    public float FuerzaSalto = 5f;
    private int MaxSaltos = 3;
    public int saltoActual = 0;
    public float escalaSalto;
    private Vector3 escalaOriginal;

    [Header("Control de distancia del salto")]
    public float velocidadMaximaEnSalto = 7f;

    [Header("Suelo")]
    public float radioSuelo = 1f;
    public LayerMask layerSuelo;

    [Header("Detección de atasco")]
    public float tiempoMaximoAtascado = 1f;
    private float tiempoSinAvanzar = 0f;
    private float ultimaPosicionX;

    [Header("Audio")]
    public AudioSource audioJump;

    [Header("Efectos pato")]
    public GameObject efectoSaltar;
    private Animator animatorSaltar;

    [Header("Textura cambio")]
    public Texture texturaMaxSalto;
    public Texture texturaNormal;
    public Texture texturaFlash;
    private Renderer modeloRenderer;
    private Coroutine rutinaFlash;

    private bool MaxSalto = false;

    // Evita saltos mientras se mantiene pulsado
    // el dedo o la tecla al comenzar la partida.
    public bool entradaBloqueada = true;

    public bool IsGrounded { get; private set; }

    public bool BoostLentoActivo => boostLentoActivo;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        velocidadActual = velocidad;
        ultimaPosicionX = transform.position.x;
        escalaOriginal = transform.localScale; //Guardo la escala original
        animatorSaltar = efectoSaltar.GetComponent<Animator>();
        modeloRenderer = this.GetComponent<Renderer>();


    }

    void Update()
    {
        if (IsGrounded)
        {
            velocidadActual = Mathf.Min(
                velocidadActual + aceleracion * Time.deltaTime,
                velocidadMaxima
            );
        }

        //El boost modifica la velocidad aplicada, pero no reinicia la aceleración acumulada.
        float velocidadAplicada = boostLentoActivo? velocidad : velocidadActual;

        // Movimiento hacia delante
        Vector3 Velocidad = rb.linearVelocity;

        // Mantener la misma velocidad horizontal en el suelo y en el aire
        Velocidad.x = velocidadAplicada;

        rb.linearVelocity = Velocidad;

        // Detectar cuándo se sueltan las entradas.
        if (!entradaBloqueada)
        { 
            // Salto con teclado
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Salto();
            }

            // Salto táctil
            if (Input.touchCount > 0)
            {
                Touch toque = Input.GetTouch(0);

                if (toque.phase == TouchPhase.Began)
                {
                    // Comprobar si el toque está sobre un elemento de la interfaz
                    bool tocaUI = EventSystem.current != null &&
                                  EventSystem.current.IsPointerOverGameObject(toque.fingerId);

                    if (!tocaUI)
                    {
                        Salto();
                    }
                }
            }
        }

        // Detectar el suelo
        IsGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            radioSuelo,
            layerSuelo
        );

        if (IsGrounded)
        {
            saltoActual = 0;
            if (MaxSalto)
            {
                modeloRenderer.material.mainTexture = texturaNormal;
                MaxSalto = false;
            }
                
        }
    }

    public void BloquearEntrada()
    {
        entradaBloqueada = true;
    }

    public void ActivarBoostLento()
    {
        if (rutinaBoostLento != null)
        {
            StopCoroutine(rutinaBoostLento);
        }

        rutinaBoostLento = StartCoroutine(BoostLento());
    }

    public void ActivarBoostLentoRevivir()
    {
        if (rutinaBoostLento != null)
        {
            StopCoroutine(rutinaBoostLentoRevivir);
        }

        rutinaBoostLentoRevivir = StartCoroutine(BoostLentoRev());
    }

    private IEnumerator BoostLento()
    {
        boostLentoActivo = true;

        yield return new WaitForSeconds(duracionBoostLento);

        boostLentoActivo = false;
        rutinaBoostLento = null;
    }

    private IEnumerator BoostLentoRev()
    {
        boostLentoActivo = true;

        yield return new WaitForSeconds(duracionBoostLento2);

        boostLentoActivo = false;
        rutinaBoostLento = null;
    }

    public void ReiniciarVelocidad()
    {
        velocidadActual = velocidad;
        boostLentoActivo = false;

        if (rutinaBoostLento != null)
        {
            StopCoroutine(rutinaBoostLento);
            rutinaBoostLento = null;
        }

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void FixedUpdate()
    {
        Muerte muerte = GetComponent<Muerte>();
        float avance = transform.position.x - ultimaPosicionX;

        if (avance < 0.01f)
        {
            tiempoSinAvanzar += Time.fixedDeltaTime;

            if (tiempoSinAvanzar >= tiempoMaximoAtascado)
            {
                Debug.Log("Muerte por no avanzar");
                tiempoSinAvanzar = 0f;
                ultimaPosicionX = transform.position.x;
                muerte.Death();
            }
        }
        else
        {
            tiempoSinAvanzar = 0f;
        }

        ultimaPosicionX = transform.position.x;
    }

    public void Salto()
    {
        if (entradaBloqueada)
            return;

        if (saltoActual >= MaxSaltos)
            return;

        saltoActual++;

        //Activo la rutina flash
        if(saltoActual == 2)
        {
            rutinaFlash = StartCoroutine(RutinaFlash());
        }

        //Cambio la textura al llegar al maximo de saltos
        if(saltoActual>= MaxSaltos)
        {
            StopCoroutine(rutinaFlash);
            modeloRenderer.material.mainTexture = texturaMaxSalto;
            MaxSalto = true;
        }

        //Efecto saltar
        animatorSaltar.SetTrigger("Salto");


        MissionManager.Instance?.RegisterJump(saltoActual); //Registro el salto en el mision manager

        Vector3 Velocidad = rb.linearVelocity;
        Velocidad.y = 0f;
        rb.linearVelocity = Velocidad;

        rb.AddForce(
            Vector3.up * FuerzaSalto,
            ForceMode.Impulse
        );
        StartCoroutine(AnimarEscala());

        audioJump.Play();
    }

    private IEnumerator AnimarEscala()
    {
        float duracion = 0.1f;
        float tiempo = 0f;

        Vector3 escalaReducida = Vector3.one * escalaSalto;

        // Reducir escala gradualmente
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            transform.localScale = Vector3.Lerp(
                escalaOriginal,
                escalaReducida,
                tiempo / duracion
            );
            yield return null;
        }

        tiempo = 0f;

        // Recuperar escala gradualmente
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            transform.localScale = Vector3.Lerp(
                escalaReducida,
                escalaOriginal,
                tiempo / duracion
            );
            yield return null;
        }

        transform.localScale = escalaOriginal;
    }

    private IEnumerator RutinaFlash()
    {
        modeloRenderer.material.mainTexture = texturaFlash;
        yield return new WaitForSeconds(0.2f);
        modeloRenderer.material.mainTexture = texturaNormal;
        yield return new WaitForSeconds(0.2f);
        modeloRenderer.material.mainTexture = texturaFlash;
        yield return new WaitForSeconds(0.2f);
        modeloRenderer.material.mainTexture = texturaNormal;
    }


    public void VolverATexturaNormal()
    {
        modeloRenderer.material.mainTexture = texturaNormal;
    }
}

