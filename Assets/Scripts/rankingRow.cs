using TMPro;
using UnityEngine;

public class rankingRow : MonoBehaviour
{
    [Header("Textos")]
    [SerializeField] private TMP_Text positionText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Cajas de puntuación")]
    [SerializeField] private GameObject normalBox;
    [SerializeField] private GameObject firstBox;
    [SerializeField] private GameObject secondBox;
    [SerializeField] private GameObject thirdBox;
    [SerializeField] private GameObject currentPlayerBox;

    public void Setup(
        string playerName,
        string score,
        int position,
        bool isCurrentPlayer)
    {
        // Mostrar datos
        positionText.text = position > 0
            ? position + "º"
            : "-";

        nameText.text = playerName;
        scoreText.text = score;

        // Por defecto, caja normal
        GameObject selectedBox = normalBox;

        // El jugador actual tiene prioridad visual
        if (isCurrentPlayer && currentPlayerBox != null)
        {
            selectedBox = currentPlayerBox;
        }
        else
        {
            switch (position)
            {
                case 1:
                    selectedBox = firstBox;
                    break;

                case 2:
                    selectedBox = secondBox;
                    break;

                case 3:
                    selectedBox = thirdBox;
                    break;
            }
        }

        // Activar únicamente la caja correspondiente
        if (normalBox != null)
            normalBox.SetActive(selectedBox == normalBox);

        if (firstBox != null)
            firstBox.SetActive(selectedBox == firstBox);

        if (secondBox != null)
            secondBox.SetActive(selectedBox == secondBox);

        if (thirdBox != null)
            thirdBox.SetActive(selectedBox == thirdBox);

        if (currentPlayerBox != null)
            currentPlayerBox.SetActive(selectedBox == currentPlayerBox);
    }
}
