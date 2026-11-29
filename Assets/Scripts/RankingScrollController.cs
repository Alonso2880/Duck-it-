using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RankingScrollController : MonoBehaviour
{
    [Header("Ranking principal")]
    [SerializeField] private Transform rankingContent;

    [Header("Ranking del popup de muerte")]
    [SerializeField] private Transform deathRankingContent;

    [Header("Prefab")]
    [SerializeField] private rankingRow rowPrefab;

    [Header("Menú principal")]
    [SerializeField] private TMP_Text playerPositionTextMainMenu;

    public void Refresh(
        List<RankingManager.RankingEntry> ranking,
        string currentName)
    {
        // Buscar al jugador actual
        int playerIndex = -1;

        if (ranking != null &&
            !string.IsNullOrWhiteSpace(currentName))
        {
            playerIndex = ranking.FindIndex(p =>
                p != null &&
                !string.IsNullOrWhiteSpace(p.name) &&
                p.name.Trim().Equals(
                    currentName.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        Debug.Log("Índice del jugador: " + playerIndex);

        // Generar ranking principal
        PopulateRanking(
            rankingContent,
            ranking,
            playerIndex,
            currentName
        );

        // Generar ranking del popup de muerte
        if (deathRankingContent != null &&
            deathRankingContent != rankingContent)
        {
            PopulateRanking(
                deathRankingContent,
                ranking,
                playerIndex,
                currentName
            );
        }

        // Actualizar posición del menú principal
        if (playerPositionTextMainMenu != null)
        {
            playerPositionTextMainMenu.text =
                playerIndex != -1
                ? (playerIndex + 1) + "º"
                : "-";
        }
    }

    private void PopulateRanking(
        Transform content,
        List<RankingManager.RankingEntry> ranking,
        int playerIndex,
        string currentName)
    {
        if (content == null)
            return;

        // Eliminar filas anteriores
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }

        if (ranking == null)
            return;

        // Crear una fila por cada jugador
        for (int i = 0; i < ranking.Count; i++)
        {
            var player = ranking[i];

            if (player == null)
                continue;

            rankingRow newRow = Instantiate(
                rowPrefab,
                content,
                false
            );

            bool isCurrentPlayer = (i == playerIndex);

            newRow.Setup(
                player.name,
                player.score.ToString("0.##"),
                i + 1,
                isCurrentPlayer
            );

            Debug.Log(
                "Fila creada: " + (i + 1) +
                " - " + player.name
            );
        }

        // Si el jugador actual no aparece en el ranking,
        // añadirlo al final como jugador sin clasificar.
        if (playerIndex == -1 &&
            !string.IsNullOrWhiteSpace(currentName))
        {
            rankingRow newRow = Instantiate(
                rowPrefab,
                content,
                false
            );

            newRow.Setup(
                currentName,
                "0",
                0,
                true
            );
        }
    }
}
