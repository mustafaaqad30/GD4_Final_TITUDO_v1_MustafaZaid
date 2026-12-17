using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject gamePanel;

    [Header("Final Scores")]
    public TMP_Text player1FinalScoreText;
    public TMP_Text player2FinalScoreText;

    [Header("Player Names")]
    public TMP_Text player1NameText;
    public TMP_Text player2NameText;

    [Header("Result Objects")]
    public GameObject wonText;
    public GameObject loseText;
    public TMP_Text winnerText;

    private BoardGameManager gameManager;
    private bool resultShown;

    private void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (wonText != null)
            wonText.SetActive(false);

        if (loseText != null)
            loseText.SetActive(false);

        if (winnerText != null)
            winnerText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (resultShown)
            return;

        if (gameManager == null)
            gameManager = BoardGameManager.Instance;

        if (gameManager == null ||
            !gameManager.IsSpawned ||
            !gameManager.GameFinished.Value)
            return;

        ShowFinalResult();
    }

    private void ShowFinalResult()
    {
        int p1Score = gameManager.Player1Score.Value;
        int p2Score = gameManager.Player2Score.Value;
        int winner = gameManager.FinalWinner.Value;
        int localPlayer = gameManager.GetLocalPlayerNumber();

        if (winner < 0 || winner > 2)
            return;

        if (localPlayer < 0 || localPlayer > 1)
            return;

        // Final scores
        if (player1FinalScoreText != null)
            player1FinalScoreText.text = p1Score.ToString();

        if (player2FinalScoreText != null)
            player2FinalScoreText.text = p2Score.ToString();

        // Player names
        if (player1NameText != null)
            player1NameText.text = GetPlayerName(0);

        if (player2NameText != null)
            player2NameText.text = GetPlayerName(1);

        // Local player result
        bool isDraw = winner == 2;
        bool isWinner = !isDraw && winner == localPlayer;
        bool isLoser = !isDraw && winner != localPlayer;

        if (wonText != null)
            wonText.SetActive(isWinner);

        if (loseText != null)
            loseText.SetActive(isLoser);

        // Draw result
        if (winnerText != null)
        {
            winnerText.text = "DRAW!";
            winnerText.gameObject.SetActive(isDraw);
        }

        resultShown = true;

        if (gamePanel != null)
            gamePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Debug.Log("[GameOverUI] Final result displayed.");
    }

    private string GetPlayerName(int playerIndex)
    {
        GamePlayerNames names = GamePlayerNames.Instance;

        if (names != null && names.IsSpawned)
            return names.GetPlayerName(playerIndex);

        return $"Player {playerIndex + 1}";
    }
}