using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RankingUIManager : MonoBehaviour
{
    public int MejorPos { get; private set; } = -1;
    public TMP_Text mejorPosText;

    [Header("Ranking Manager")]
    public RankingManager rankingManager;

    [Header("PRIMER PUESTO")]
    public TMP_Text firstNameText;
    public TMP_Text firstScoreText;

    [Header("SEGUNDO PUESTO")]
    public TMP_Text secondNameText;
    public TMP_Text secondScoreText;

    [Header("TERCER PUESTO")]
    public TMP_Text thirdNameText;
    public TMP_Text thirdScoreText;

    [Header("JUGADOR ACTUAL")]
    public TMP_Text playerPositionText;
    public TMP_Text playerPositionTextMainMenu;
    public TMP_Text playerNameText;
    public TMP_Text playerScoreText;

    [Header("RANKING POPUP DE MUERTE - TOP 3")]
    public TMP_Text deathFirstNameText;
    public TMP_Text deathFirstScoreText;

    public TMP_Text deathSecondNameText;
    public TMP_Text deathSecondScoreText;

    public TMP_Text deathThirdNameText;
    public TMP_Text deathThirdScoreText;

    [Header("RANKING POPUP DE MUERTE - OTROS 3 JUGADORES")]

    public TMP_Text deathFourthPositionText;
    public TMP_Text deathFourthNameText;
    public TMP_Text deathFourthScoreText;

    public TMP_Text deathFifthPositionText;
    public TMP_Text deathFifthNameText;
    public TMP_Text deathFifthScoreText;

    public TMP_Text deathSixthPositionText;
    public TMP_Text deathSixthNameText;
    public TMP_Text deathSixthScoreText;


    private void OnEnable()
    {
        if (rankingManager != null)
            rankingManager.OnScoreSaved += UpdateRanking;
    }

    private void OnDisable()
    {
        if (rankingManager != null)
            rankingManager.OnScoreSaved -= UpdateRanking;
    }

    public void UpdateRanking()
    {
        if (rankingManager != null)
            rankingManager.LoadRanking(DisplayRanking);
    }

    private void DisplayRanking(List<RankingManager.RankingEntry> ranking)
    {
        if (ranking == null)
        {
            Debug.LogError("No se pudo cargar el ranking.");
            return;
        }

        //Debug.Log("Ranking recibido: " + ranking.Count + " jugadores.");
        //Debug.Log("Jugador actual: " + rankingManager.CurrentPlayerName);

        // =====================================
        // RANKING PRINCIPAL - TOP 3
        // =====================================

        SetPlayerData(ranking, 0, firstNameText, firstScoreText);
        SetPlayerData(ranking, 1, secondNameText, secondScoreText);
        SetPlayerData(ranking, 2, thirdNameText, thirdScoreText);


        // =====================================
        // BUSCAR JUGADOR ACTUAL
        // =====================================

        string currentName = rankingManager.CurrentPlayerName;

        int playerIndex = -1;

        if (!string.IsNullOrWhiteSpace(currentName))
        {
            playerIndex = ranking.FindIndex(p =>
                p != null &&
                !string.IsNullOrWhiteSpace(p.name) &&
                p.name.Trim().Equals(
                    currentName.Trim(),
                    System.StringComparison.OrdinalIgnoreCase
                )
            );
        }

        // =====================================
        // CALCULAR MEJOR POSICIÓN DEL JUGADOR
        // =====================================

        if (playerIndex != -1)
        {
            MejorPos = playerIndex + 1;
            mejorPosText.text = MejorPos + "º";
        }
        else
        {
            MejorPos = -1;
            mejorPosText.text = "-";
        }

        Debug.Log("Mejor posición del jugador: " + MejorPos);

        //Debug.Log("Índice del jugador: " + playerIndex);


        // =====================================
        // RANKING POPUP DE MUERTE - TOP 3
        // =====================================

        SetPlayerData(ranking, 0, deathFirstNameText, deathFirstScoreText);
        SetPlayerData(ranking, 1, deathSecondNameText, deathSecondScoreText);
        SetPlayerData(ranking, 2, deathThirdNameText, deathThirdScoreText);


        // =====================================
        // CALCULAR LOS 3 PUESTOS ADICIONALES
        // =====================================

        int extraStartIndex;

        if (playerIndex >= 4)
        {
            // Jugador en puesto 5 o inferior:
            // Mostrar uno por encima, el jugador y uno por debajo.

            extraStartIndex = playerIndex - 1;
        }
        else
        {
            // Jugador en puesto 1, 2, 3 o 4:
            // Mostrar los puestos 4, 5 y 6.

            extraStartIndex = 3;
        }


        // =====================================
        // MOSTRAR LOS 3 PUESTOS ADICIONALES
        // =====================================

        SetDeathPlayerData(
            ranking,
            extraStartIndex,
            deathFourthPositionText,
            deathFourthNameText,
            deathFourthScoreText
        );

        SetDeathPlayerData(
            ranking,
            extraStartIndex + 1,
            deathFifthPositionText,
            deathFifthNameText,
            deathFifthScoreText
        );

        SetDeathPlayerData(
            ranking,
            extraStartIndex + 2,
            deathSixthPositionText,
            deathSixthNameText,
            deathSixthScoreText
        );


        // =====================================
        // MOSTRAR DATOS DEL JUGADOR ACTUAL
        // =====================================

        if (playerIndex != -1)
        {
            var player = ranking[playerIndex];

            string position = (playerIndex + 1) + "º";
            string score = player.score.ToString("0.##");

            playerPositionText.text = position;
            playerNameText.text = player.name;
            playerScoreText.text = score;

            playerPositionTextMainMenu.text = position;

            //Debug.Log("Jugador mostrado: " + player.name);
        }
        else
        {
            playerPositionText.text = "-";
            playerNameText.text = currentName;
            playerScoreText.text = "0";

            playerPositionTextMainMenu.text = "-";
        }
    }


    // =====================================
    // MOSTRAR JUGADOR - RANKING NORMAL
    // =====================================

    private void SetPlayerData(
        List<RankingManager.RankingEntry> ranking,
        int index,
        TMP_Text nameText,
        TMP_Text scoreText)
    {
        if (index >= 0 && index < ranking.Count && ranking[index] != null)
        {
            if (nameText != null)
                nameText.text = ranking[index].name;

            if (scoreText != null)
                scoreText.text = ranking[index].score.ToString("0.##");
        }
        else
        {
            if (nameText != null)
                nameText.text = "---";

            if (scoreText != null)
                scoreText.text = "0";
        }
    }


    // =====================================
    // MOSTRAR JUGADOR - POPUP DE MUERTE
    // =====================================

    private void SetDeathPlayerData(
        List<RankingManager.RankingEntry> ranking,
        int index,
        TMP_Text positionText,
        TMP_Text nameText,
        TMP_Text scoreText)
    {
        if (index >= 0 && index < ranking.Count && ranking[index] != null)
        {
            if (positionText != null)
                positionText.text = (index + 1) + "º";

            if (nameText != null)
                nameText.text = ranking[index].name;

            if (scoreText != null)
                scoreText.text = ranking[index].score.ToString("0.##");
        }
        else
        {
            if (positionText != null)
                positionText.text = "---";

            if (nameText != null)
                nameText.text = "---";

            if (scoreText != null)
                scoreText.text = "0";
        }
    }
}



