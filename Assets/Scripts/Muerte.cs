using UnityEngine;
using TMPro;
public class Muerte : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject canvasMuerte;
    public GameObject canvasMuerteNormal;
    public GameObject CanvasMuerteRecord;
    public GameObject canvasMuerteAnuncio;

    public CanvasMuerte can;

    [Header("Textos distancia")]
    public TMP_Text textoDistanciaConseguida;
    public TMP_Text textoDistanciaRecord;
    public TMP_Text textoDistanciaRecordNormal;

    public DistanciaMonedas DM;

    [Header("Ranking")]
    public EnviarRanking enviar;

    public RankingUIManager rankingUI;

    [Header("Control del pato")]
    public ControladorPato control;


    public void Death()
    {
        // Bloquear inmediatamente cualquier entrada
        control.BloquearEntrada();

        // Detener completamente el movimiento
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Desactivar el controlador
        control.enabled = false;

        Time.timeScale = 0f;

        float probabilidad = Random.value;

        DM.ActualizarMonedas();

        // Comprobar y actualizar récord
        bool nuevoRecord = HaHechoRecord();

        if (nuevoRecord)
        {
            DM.recordDistancia = DM.distancia;
        }

        // Actualizar los textos de distancia
        textoDistanciaConseguida.text = DM.distancia.ToString("F1");
        textoDistanciaRecord.text = DM.recordDistancia.ToString("F1");
        textoDistanciaRecordNormal.text = DM.recordDistancia.ToString("F1");

        enviar.SubmitScore(DM.recordDistancia);
        rankingUI.UpdateRanking();

        if (nuevoRecord)
        {
            CanvasMuerteRecord.SetActive(true);
        }
        else
        {
            canvasMuerteNormal.SetActive(true);
        }

        if (probabilidad <= 0.25f)
        {
            canvasMuerteAnuncio.SetActive(true);
            can.IniciarCountdown();
        }
        else
        {
            canvasMuerte.SetActive(true);
        }

        // Actualizar los textos del canvas principal
        can.ActualizarRecord();
    }

    public bool HaHechoRecord()
    {
        if(DM.distancia >= DM.recordDistancia)
        {
            return true;
        }
        return false;
    }
}
