using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasMuerte : MonoBehaviour
{
    [Header("Spawn")]
    public GameObject Spawn;

    [Header("Referencias")]
    public GameObject DM;
    public GameObject DMObjeto;
    public MapaInfinito mapin;
    public GameObject pato;
    public TransicionPaneles transicionPaneles;

    public ControladorPato control;

    public CheckPoints check;

    /*public EnviarRanking enviar;

    public RankingUIManager rankingUI;*/

    [Header("Canvas")]
    public GameObject CanvIn;
    public GameObject CanvMuerte;
    public GameObject canvasMuerteAnuncio;
    public GameObject canvasMuerteAnuncioPrimero;
    public GameObject canvasMuerteAnuncioSegundo;
    public GameObject canvasMuerteNormal;
    public GameObject CanvasMuerteRecord;

    public GameObject BarraLateral;

    [Header("Temporizador anuncio")]
    public Image circuloCountdown;
    public Image circuloCountdown2;
    public GameObject botonPlay;

    [Header("CountDown")]
    public GameObject uno;
    public GameObject dos;
    public GameObject tres;
    public GameObject start;
    private Coroutine countdown;

    [Header("Textos")]
    [SerializeField] private TMP_Text textoMonedas;
    [SerializeField] private TMP_Text textoDistancia;

    [SerializeField] private TMP_Text textoRecordDistancia;

    [Header("Audio")]
    public AudioSource audioClick;
    public AudioSource audioMenu;
    public AudioSource audioJuego;

    [Header("Efectos pato")]
    public GameObject Splash;

    //Funcion que permite reintentar desde el punto de partida
    public void reintentar()
    {
        audioClick.Play();
        Time.timeScale = 1f;

        pato.transform.position = Spawn.transform.position;

        Detectar detectar = pato.GetComponent<Detectar>();
        ControladorPato cont = pato.GetComponent<ControladorPato>();

        /* textoDistancia.text = dm.distancia.ToString("F1") + " m";
         if (dm.distancia > dm.recordDistancia)
         {
             dm.recordDistancia = dm.distancia;
             textoRecordDistancia.text = dm.recordDistancia.ToString("F1");
         }*/

        //Efectos pato
        Splash.SetActive(false);
        Animator animatorSplash = Splash.GetComponent<Animator>();
        animatorSplash.SetBool("Death", false);

        control.entradaBloqueada = false;
        detectar.ResetearDistancia();
        CanvMuerte.gameObject.SetActive(false); //Apago el canvas
        CanvasMuerteRecord.SetActive(false);
        canvasMuerteNormal.SetActive(false);

        cont.ReiniciarVelocidad();
        cont.saltoActual = 0;
        cont.VolverATexturaNormal();
        mapin.ReiniciarMapa();
        StartCoroutine(CountDown(cont));
    }

    //Funcion que vuelve al menu
    public void Menu()
    {
        audioClick.Play();
        audioJuego.Stop();
        audioMenu.Play();

        Detectar detectar = pato.GetComponent<Detectar>();
        DistanciaMonedas dm = DM.GetComponent<DistanciaMonedas>();
        ControladorPato cont = pato.GetComponent<ControladorPato>();

        // BLOQUEAR Y DETENER COMPLETAMENTE AL PATO
        cont.BloquearEntrada();
        cont.ReiniciarVelocidad();
        cont.enabled = false;

        pato.transform.position = Spawn.transform.position;
        cont.saltoActual = 0;
        cont.VolverATexturaNormal();
        detectar.ResetearDistancia();

        mapin.ReiniciarMapa();

        CanvMuerte.gameObject.SetActive(false);

        CanvIn.gameObject.SetActive(true);
        textoMonedas.text = dm.monedas.ToString();


        if (dm.distancia > dm.recordDistancia)
        {
            dm.recordDistancia = dm.distancia;
        }

        // Mostrar siempre el récord
        textoRecordDistancia.text = dm.recordDistancia.ToString("F1") + " m";
        textoDistancia.text = dm.recordDistancia.ToString("F1") + " m";

        CanvasMuerteRecord.SetActive(false);
        canvasMuerteNormal.SetActive(false);
        BarraLateral.SetActive(true);
        DMObjeto.SetActive(false);

        // Efectos pato
        Splash.SetActive(false);
        Animator animatorSplash = Splash.GetComponent<Animator>();
        animatorSplash.SetBool("Death", false);
    }

    //Funcion que permite revivir tras el ultimo checkpoint si tienes 10 monedas

    public void Revivir()
    {
        audioClick.Play();
        //Referencias 
        Detectar detectar = pato.GetComponent<Detectar>();
        ControladorPato cont = pato.GetComponent<ControladorPato>();
        Rigidbody rb = pato.GetComponent<Rigidbody>();

        GameObject UltimoCheckPoint = check.UltimoCheck; //Obtenemos la referencia del ultimo checkpoint

        //Detener completamente el movimiento
        cont.BloquearEntrada();
        cont.enabled = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        //Teletransportar al ultimo checkpoint
        pato.transform.position = UltimoCheckPoint.transform.position; //Cambiamos la posicion del pato al del checkpoint

        // Reiniciar la física después del teletransporte
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        //Reseteos de la distancia y de los saltos
        cont.saltoActual = 0;
        control.entradaBloqueada = true;
        cont.ActivarBoostLentoRevivir();

        //Ocultar canvas muerte
        CanvMuerte.gameObject.SetActive(false);
        canvasMuerteAnuncio.SetActive(false);
        canvasMuerteAnuncioPrimero.SetActive(true);
        canvasMuerteAnuncioSegundo.SetActive(false);
        CanvasMuerteRecord.SetActive(false);
        canvasMuerteNormal.SetActive(false);

        botonPlay.SetActive(false);

        countdown = null;

        //Efectos pato
        Splash.SetActive(false);
        Animator animatorSplash = Splash.GetComponent<Animator>();
        animatorSplash.SetBool("Death", false);
        cont.VolverATexturaNormal();

        Time.timeScale = 1f;
        StartCoroutine(CountDown(cont));
    }

    public IEnumerator CountDown(ControladorPato cont)
    {
        // Bloquear al pato durante toda la cuenta atrás
        cont.BloquearEntrada();
        cont.enabled = false;

        // Eliminar cualquier movimiento residual
        Rigidbody rb = cont.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        tres.SetActive(true);
        yield return new WaitForSeconds(1f);

        tres.SetActive(false);
        dos.SetActive(true);
        yield return new WaitForSeconds(1f);

        dos.SetActive(false);
        uno.SetActive(true);
        yield return new WaitForSeconds(1f);

        uno.SetActive(false);
        start.SetActive(true);
        yield return new WaitForSeconds(1f);

        start.SetActive(false);

        // Reactivar el controlador
        cont.enabled = true;

        // Esperar un frame antes de aceptar entradas
        yield return null;

        cont.entradaBloqueada = false;
    }

    public void monedas()
    {
        DistanciaMonedas dm = DM.GetComponent<DistanciaMonedas>();
        Debug.Log("Hola");
        if (dm.monedas >= 10)
        {
            Debug.Log("Revivir activado");
            dm.monedas -= 10;
            dm.ActualizarMonedas();
            Revivir();
        }
        else
        {
            Debug.Log("Revivir denegado");
        }
    }

    public void VerAnuncio()
    {
        if (countdown != null)
        {
            StopCoroutine(countdown);
            countdown = null;
        }

        canvasMuerteAnuncioPrimero.SetActive(false);
        canvasMuerteAnuncioSegundo.SetActive(true);
        countdown = StartCoroutine(CountdownAnuncio2());
    }

    public void IniciarCountdown()
    {
        countdown = StartCoroutine(CountdownAnuncio());
    }

    public IEnumerator CountdownAnuncio()
    {
        float duracion = 10f;
        float tiempoTranscurrido = 0f;

        // El círculo empieza lleno
        circuloCountdown.fillAmount = 1f;

        while (tiempoTranscurrido < duracion)
        {
            tiempoTranscurrido += Time.unscaledDeltaTime;

            // Reducimos progresivamente el círculo
            circuloCountdown.fillAmount =
                1f - (tiempoTranscurrido / duracion);

            yield return null;
        }

        circuloCountdown.fillAmount = 0f;

        Debug.Log("Empezado");

        canvasMuerteAnuncio.SetActive(false);
        canvasMuerteAnuncioPrimero.SetActive(true);
        CanvMuerte.SetActive(true);

        countdown = null;
    }

    public IEnumerator CountdownAnuncio2()
    {
        float duracion = 10f;
        float tiempoTranscurrido = 0f;

        // El círculo empieza lleno
        circuloCountdown2.fillAmount = 1f;

        while (tiempoTranscurrido < duracion)
        {
            tiempoTranscurrido += Time.unscaledDeltaTime;

            // Reducimos progresivamente el círculo
            circuloCountdown2.fillAmount =
                1f - (tiempoTranscurrido / duracion);

            yield return null;
        }

        circuloCountdown2.fillAmount = 0f;

        Debug.Log("Empezado");

        //Lo que pasa tras el final
        botonPlay.SetActive(true);

        countdown = null;
    }

    public void ActualizarRecord()
    {
        DistanciaMonedas dm = DM.GetComponent<DistanciaMonedas>();

        textoRecordDistancia.text = dm.recordDistancia.ToString("F1") + " m";
        textoDistancia.text = dm.recordDistancia.ToString("F1") + " m";
    }
}
