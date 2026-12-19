using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Game Text")]
    [SerializeField] private TMP_Text targetText;
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text player1TotalText;
    [SerializeField] private TMP_Text player2TotalText;
    [SerializeField] private TMP_Text turnText;

    [Header("Round Progress")]
    [SerializeField] private Image[] roundIndicators = new Image[8];
    [SerializeField] private Color reachedRoundColor = new Color32(0, 137, 156, 255);
    [SerializeField] private Color pendingRoundColor = new Color32(53, 54, 83, 255);

    [Header("Your Turn Indicator")]
    [SerializeField] private GameObject yourTurnPanel;

    [Header("Player Names")]
    [SerializeField] private TMP_Text player1NameText;
    [SerializeField] private TMP_Text player2NameText;

    [Header("Score Text")]
    [SerializeField] private TMP_Text player1ScoreText;
    [SerializeField] private TMP_Text player2ScoreText;

    [Header("Mana Text")]
    [SerializeField] private TMP_Text manaText;

    [Header("Target Selection")]
    [SerializeField] private TMP_InputField targetInput;
    [SerializeField] private Button confirmTargetButton;
    [SerializeField] private GameObject targetSelectionBackground;

    [Header("Panel")]
    [SerializeField] private CanvasGroup gamePanelCanvasGroup;

    [Header("Round Result")]
    [SerializeField] private GameObject roundResultPanel;
    [SerializeField] private GameObject roundWinText;
    [SerializeField] private GameObject roundLoseText;
    [SerializeField] private GameObject roundDrawText;
    [SerializeField] private TMP_Text roundPointsText;

    [Header("Coin Flip")]
    [SerializeField] private Button headsButton;
    [SerializeField] private Button tailsButton;
    [SerializeField] private TMP_Text coinFlipStatusText;
    [SerializeField] private TMP_Text coinFaceText;
    [SerializeField] private GameObject coinPanel;

    [SerializeField]
    private float coinResultDisplaySeconds = 3f;

    private int shownCoinResult = -1;
    private float coinResultEndsAt;
    private int lastSelectionRound = -1;
    private bool targetSubmittedLocally;


    private BoardGameManager gameManager;

    private void Start()
    {
        gameManager = BoardGameManager.Instance;

        if (confirmTargetButton != null)
            confirmTargetButton.onClick.AddListener(ConfirmTarget);

        if (headsButton != null)
            headsButton.onClick.AddListener(ChooseHeads);

        if (tailsButton != null)
            tailsButton.onClick.AddListener(ChooseTails);

        HideGamePanel();
    }

    private void Update()
    {
        if (BoardGameManager.Instance == null)
        {
            HideGamePanel();
            return;
        }

        if (gameManager != BoardGameManager.Instance)
            shownCoinResult = -1;

        gameManager = BoardGameManager.Instance;

        if (!gameManager.GameStarted.Value)
        {
            HideGamePanel();
            return;
        }

        ShowGamePanel();

        UpdateGameTexts();
        UpdateCoinFace();
        UpdateScores();
        UpdateMana();
        UpdateTargetSelection();
        UpdateRoundResult();
        UpdateRoundProgress();
        UpdateYourTurnIndicator();
    }

    // =====================================
    // PLAYER NAMES
    // =====================================

    private string GetPlayerName(int playerIndex)
    {
        GamePlayerNames names = GamePlayerNames.Instance;

        if (names != null && names.IsSpawned)
        {
            string name = names.GetPlayerName(playerIndex);

            if (!string.IsNullOrWhiteSpace(name))
                return name;
        }

        return $"Player {playerIndex + 1}";
    }

    // =====================================
    // GAME TEXT
    // =====================================

    private void UpdateGameTexts()
    {
        if (roundText != null)
        {
            roundText.text =
                gameManager.CurrentRound.Value.ToString();
        }

        int localPlayer = gameManager.GetLocalPlayerNumber();

        if (player1TotalText != null)
        {
            int displayedP1Total =
                localPlayer == 0
                    ? gameManager.Player1Total.Value
                    : gameManager.Player1VisibleTotal.Value;

            player1TotalText.text =
                displayedP1Total.ToString();
        }

        if (player2TotalText != null)
        {
            int displayedP2Total =
                localPlayer == 1
                    ? gameManager.Player2Total.Value
                    : gameManager.Player2VisibleTotal.Value;

            player2TotalText.text =
                displayedP2Total.ToString();
        }

        if (targetText != null)
        {
            targetText.text = gameManager.TargetSelected.Value
                ? gameManager.TargetNumber.Value.ToString()
                : "?";
        }
    }

    // =====================================
    // SCORES WITH PLAYER NAMES
    // =====================================

    private void UpdateScores()
    {
        if (player1NameText != null)
            player1NameText.text = GetPlayerName(0);

        if (player2NameText != null)
            player2NameText.text = GetPlayerName(1);

        if (player1ScoreText != null)
        {
            player1ScoreText.text =
                gameManager.Player1Score.Value.ToString();
        }

        if (player2ScoreText != null)
        {
            player2ScoreText.text =
                gameManager.Player2Score.Value.ToString();
        }
    }

    // =====================================
    // COIN FLIP DISPLAY
    // =====================================

    private void UpdateCoinFace()
    {
        int result = gameManager.CoinResult.Value;

        if (result != shownCoinResult)
        {
            shownCoinResult = result;
            coinResultEndsAt = Time.unscaledTime + coinResultDisplaySeconds;
        }

        bool showingResult = result >= 0 && Time.unscaledTime < coinResultEndsAt;
        bool choosingSide = result < 0 && !gameManager.TargetSelected.Value &&
            !gameManager.RoundEnded.Value && !gameManager.GameFinished.Value;

        if (coinPanel != null && coinPanel.activeSelf != (choosingSide || showingResult))
            coinPanel.SetActive(choosingSide || showingResult);

        if (coinFaceText != null)
            coinFaceText.text = result == 0 ? "H" : result == 1 ? "T" : "?";

        if (coinFlipStatusText != null && result >= 0)
            coinFlipStatusText.text = showingResult
                ? $"Coin: {(result == 0 ? "Heads" : "Tails")} | {GetPlayerName(gameManager.TargetChooser.Value)} won"
                : "";
    }

    // =====================================
    // MANA
    // =====================================

    private void UpdateMana()
    {
        if (manaText == null)
            return;

        int localPlayer = gameManager.GetLocalPlayerNumber();

        if (localPlayer == 0)
        {
            manaText.text =
                gameManager.Player1Mana.Value.ToString();
        }
        else if (localPlayer == 1)
        {
            manaText.text =
                gameManager.Player2Mana.Value.ToString();
        }
        else
        {
            manaText.text = "0";
        }
    }

    // =====================================
    // TARGET / ROUND / GAME UI
    // =====================================

    private void UpdateRoundResult()
    {
        if (roundResultPanel == null)
            return;

        int localPlayer = gameManager.GetLocalPlayerNumber();
        int winner = gameManager.RoundWinner.Value;

        if (!gameManager.IsSpawned || !gameManager.RoundEnded.Value ||
            gameManager.GameFinished.Value || localPlayer < 0 || localPlayer > 1 ||
            winner < 0 || winner > 2)
        {
            HideRoundResult();
            return;
        }

        bool draw = winner == 2;
        bool win = winner == localPlayer;
        bool lose = !draw && !win;

        if (roundWinText != null)
            roundWinText.SetActive(win);

        if (roundLoseText != null)
            roundLoseText.SetActive(lose);

        if (roundDrawText != null)
            roundDrawText.SetActive(draw);

        if (roundPointsText != null)
        {
            roundPointsText.text = draw ? "+5 Points" : "+10 Points";
            roundPointsText.gameObject.SetActive(!lose);
        }

        // The host's round state controls both the display and its duration.
        if (!roundResultPanel.activeSelf)
            roundResultPanel.SetActive(true);
    }

    private void HideRoundResult()
    {
        if (roundResultPanel != null && roundResultPanel.activeSelf)
            roundResultPanel.SetActive(false);
    }

    private void UpdateTargetSelection()
    {
        // FINAL GAME RESULT

        if (gameManager.GameFinished.Value)
        {
            HideTargetControls();
            ShowCoinControls(false);

            int winner = gameManager.FinalWinner.Value;

            if (turnText != null)
            {
                if (winner == 2)
                {
                    turnText.text =
                        "GAME FINISHED!\nFINAL RESULT: DRAW";
                }
                else if (winner == 0 || winner == 1)
                {
                    turnText.text =
                        "GAME FINISHED!\n" +
                        $"{GetPlayerName(winner)} WINS!";
                }
                else
                {
                    turnText.text = "GAME FINISHED!";
                }
            }

            return;
        }

        // ROUND RESULT

        if (gameManager.RoundEnded.Value)
        {
            HideTargetControls();
            ShowCoinControls(false);

            int winner = gameManager.RoundWinner.Value;

            if (turnText != null)
            {
                if (winner == 2)
                {
                    turnText.text =
                        "ROUND ENDED!\n" +
                        "TIE! +5 POINTS EACH";
                }
                else if (winner == 0 || winner == 1)
                {
                    turnText.text =
                        "ROUND ENDED!\n" +
                        $"{GetPlayerName(winner)} WINS! +10";
                }
                else
                {
                    turnText.text = "ROUND ENDED!";
                }
            }

            return;
        }

        // COIN FLIP / TARGET PROPOSALS

        if (!gameManager.TargetSelected.Value)
        {
            int round = gameManager.CurrentRound.Value;

            if (lastSelectionRound != round)
            {
                lastSelectionRound = round;
                targetSubmittedLocally = false;

                if (targetInput != null)
                    targetInput.text = "";
            }

            int player = gameManager.GetLocalPlayerNumber();

            bool myReady =
                player == 0
                    ? gameManager.Player1Ready.Value
                    : player == 1 &&
                      gameManager.Player2Ready.Value;

            bool bothReady =
                gameManager.Player1Ready.Value &&
                gameManager.Player2Ready.Value;

            int p1Side = gameManager.Player1CoinSide.Value;

            if (turnText != null)
            {
                if (player < 0)
                {
                    turnText.text =
                        "Waiting for player assignment...";
                }
                else if (myReady)
                {
                    turnText.text =
                        "Target confirmed. Waiting for coin flip...";
                }
                else
                {
                    turnText.text =
                        "Choose a target (35-50) and confirm.";
                }
            }

            ShowTargetControls();

            if (targetInput != null)
            {
                targetInput.interactable =
                    !myReady && !targetSubmittedLocally;
            }

            if (confirmTargetButton != null)
            {
                confirmTargetButton.interactable =
                    player >= 0 &&
                    !myReady &&
                    !targetSubmittedLocally;
            }

            ShowCoinControls(
                player == 0 && p1Side == -1
            );

            if (coinFlipStatusText != null)
            {
                if (p1Side == -1)
                {
                    coinFlipStatusText.text =
                        player == 0
                            ? "Player 1: choose Heads or Tails"
                            : "Waiting for Player 1 to choose a coin side...";
                }
                else
                {
                    string mine =
                        (player == 0 ? p1Side : 1 - p1Side) == 0
                            ? "Heads"
                            : "Tails";

                    coinFlipStatusText.text =
                        "Your side: " + mine + " | " +
                        (bothReady
                            ? "Flipping..."
                            : "Waiting for both targets...");
                }
            }

            return;
        }

        // NORMAL TURN
        HideTargetControls();
        ShowCoinControls(false);

        int localPlayer = gameManager.GetLocalPlayerNumber();
        int currentTurn = gameManager.CurrentTurn.Value;

        if (turnText == null)
            return;

        if (yourTurnPanel != null)
        {
            turnText.text = "";
            return;
        }

        if (currentTurn == 0 || currentTurn == 1)
        {
            string playerName = GetPlayerName(currentTurn);
            turnText.text = localPlayer == currentTurn
                ? $"Your Turn - {playerName}"
                : $"{playerName}'s Turn";
        }
        else
        {
            turnText.text = "Waiting...";
        }
    }

    // =====================================
    // TARGET CONTROLS
    // =====================================

    private void ShowTargetControls()
    {
        if (targetSelectionBackground != null)
            targetSelectionBackground.SetActive(true);

        if (targetInput != null &&
            !targetInput.gameObject.activeSelf)
        {
            targetInput.text = "";
            targetInput.gameObject.SetActive(true);
        }

        if (confirmTargetButton != null)
        {
            confirmTargetButton.gameObject.SetActive(true);
        }
    }

    private void HideTargetControls()
    {
        if (targetSelectionBackground != null)
            targetSelectionBackground.SetActive(false);

        if (targetInput != null)
        {
            targetInput.gameObject.SetActive(false);
        }

        if (confirmTargetButton != null)
        {
            confirmTargetButton.gameObject.SetActive(false);
        }
    }

    // =====================================
    // TARGET CONFIRM
    // =====================================

    private void ConfirmTarget()
    {
        if (gameManager == null)
            return;

        if (!gameManager.GameStarted.Value)
            return;

        if (gameManager.GameFinished.Value ||
            gameManager.RoundEnded.Value ||
            gameManager.TargetSelected.Value)
        {
            return;
        }

        int localPlayer = gameManager.GetLocalPlayerNumber();

        if (localPlayer < 0 ||
            targetSubmittedLocally ||
            (localPlayer == 0
                ? gameManager.Player1Ready.Value
                : gameManager.Player2Ready.Value))
        {
            return;
        }

        if (targetInput == null)
            return;

        if (!int.TryParse(targetInput.text, out int target))
        {
            Debug.LogWarning("Enter a valid number.");
            return;
        }

        if (target < 35 || target > 50)
        {
            Debug.LogWarning(
                "Target must be between 35 and 50."
            );
            return;
        }

        Debug.Log("Submitting Target: " + target);

        targetSubmittedLocally = true;
        gameManager.SubmitTargetRpc(target);
    }

    // =====================================
    // COIN FLIP
    // =====================================

    private void ChooseHeads()
    {
        ChooseCoinSide(0);
    }

    private void ChooseTails()
    {
        ChooseCoinSide(1);
    }

    private void ChooseCoinSide(int side)
    {
        if (gameManager == null ||
            !gameManager.GameStarted.Value ||
            gameManager.TargetSelected.Value ||
            gameManager.RoundEnded.Value ||
            gameManager.GameFinished.Value ||
            gameManager.GetLocalPlayerNumber() != 0 ||
            gameManager.Player1CoinSide.Value != -1)
        {
            return;
        }

        gameManager.ChooseCoinSideRpc(side);
        ShowCoinControls(false);
    }

    private void ShowCoinControls(bool show)
    {
        if (headsButton != null)
            headsButton.gameObject.SetActive(show);

        if (tailsButton != null)
            tailsButton.gameObject.SetActive(show);
    }

    // =====================================
    // PANEL
    // =====================================

    private void UpdateRoundProgress()
    {
        int round = Mathf.Clamp(gameManager.CurrentRound.Value, 0, 8);
        if (roundIndicators == null) return;
        for (int i = 0; i < roundIndicators.Length; i++)
        {
            if (roundIndicators[i] != null)
                roundIndicators[i].color = i < round
                    ? reachedRoundColor : pendingRoundColor;
        }
    }

    private void UpdateYourTurnIndicator()
    {
        if (yourTurnPanel == null) return;
        int local = gameManager.GetLocalPlayerNumber();
        bool show = gameManager.GameStarted.Value &&
            gameManager.TargetSelected.Value &&
            !gameManager.RoundEnded.Value &&
            !gameManager.GameFinished.Value &&
            (local == 0 || local == 1) &&
            gameManager.CurrentTurn.Value == local;
        if (yourTurnPanel.activeSelf != show)
            yourTurnPanel.SetActive(show);
    }

    private void HideGamePanel()
    {
        HideRoundResult();

        if (yourTurnPanel != null)
            yourTurnPanel.SetActive(false);
        shownCoinResult = -1;
        if (coinPanel != null)
            coinPanel.SetActive(false);

        ShowCoinControls(false);

        if (gamePanelCanvasGroup == null)
            return;

        gamePanelCanvasGroup.alpha = 0f;
        gamePanelCanvasGroup.interactable = false;
        gamePanelCanvasGroup.blocksRaycasts = false;
    }

    private void ShowGamePanel()
    {
        if (gamePanelCanvasGroup == null)
            return;

        gamePanelCanvasGroup.alpha = 1f;
        gamePanelCanvasGroup.interactable = true;
        gamePanelCanvasGroup.blocksRaycasts = true;
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDisable()
    {
        // GameOverUI disables GamePanel after the final round.
        HideRoundResult();
    }

    private void OnDestroy()
    {
        if (headsButton != null)
            headsButton.onClick.RemoveListener(ChooseHeads);

        if (tailsButton != null)
            tailsButton.onClick.RemoveListener(ChooseTails);

        if (confirmTargetButton != null)
            confirmTargetButton.onClick.RemoveListener(ConfirmTarget);
    }
}
