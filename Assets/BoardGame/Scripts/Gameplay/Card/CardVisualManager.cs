
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class CardVisualManager : MonoBehaviour
{
    [Header("Card Prefab")]
    [SerializeField] private GameObject cardPrefab;

    [Header("Card Points")]
    [Tooltip("The point near Player 1 seat.")]
    [SerializeField] private Transform player1CardsPoint;

    [Tooltip("The point near Player 2 seat.")]
    [SerializeField] private Transform player2CardsPoint;

    [Header("Card Layout")]
    [SerializeField] private float cardSpacing = 1.2f;

    private readonly List<GameObject> player1VisualCards =
        new List<GameObject>();

    private readonly List<GameObject> player2VisualCards =
        new List<GameObject>();

    private int visualRound = -1;
    private int visualLocalPlayer = -1;

    private int previousP1Count = 0;
    private int previousP2Count = 0;

    private void Update()
    {
        BoardGameManager game = BoardGameManager.Instance;
        if (game == null || !game.IsSpawned ||
            !game.GameStarted.Value || !game.TargetSelected.Value)
        {
            ResetVisuals();
            return;
        }

        int localPlayer = game.GetLocalPlayerNumber();
        if (localPlayer < 0)
        {
            ResetVisuals();
            return;
        }

        int round = game.CurrentRound.Value;
        if (visualRound != round || visualLocalPlayer != localPlayer)
        {
            ResetVisuals();

            if (game.Player1CardCount.Value < 2 ||
                game.Player2CardCount.Value < 2)
                return;

            CreateStartingCards(game, localPlayer);

            previousP1Count = game.Player1CardCount.Value;
            previousP2Count = game.Player2CardCount.Value;
            visualRound = round;
            visualLocalPlayer = localPlayer;

            Debug.Log(
                "Starting cards created for Player " +
                (localPlayer + 1)
            );

            return;
        }

        // Player 1 drew
        if (game.Player1CardCount.Value > previousP1Count)
        {
            int cardsAdded =
                game.Player1CardCount.Value - previousP1Count;

            for (int i = 0; i < cardsAdded; i++)
            {
                CreateCard(
                    0,
                    game.Player1LastCard.Value
                );
            }

            previousP1Count = game.Player1CardCount.Value;
        }

        // Player 2 drew
        if (game.Player2CardCount.Value > previousP2Count)
        {
            int cardsAdded =
                game.Player2CardCount.Value - previousP2Count;

            for (int i = 0; i < cardsAdded; i++)
            {
                CreateCard(
                    1,
                    game.Player2LastCard.Value
                );
            }

            previousP2Count = game.Player2CardCount.Value;
        }
    }

    // =========================
    // STARTING CARDS
    // =========================

    private void CreateStartingCards(BoardGameManager game, int localPlayer)
    {
        CreateCard(0, localPlayer == 0 ? game.Player1Card1.Value : (int?)null);
        CreateCard(0, game.Player1Card2.Value);

        CreateCard(1, localPlayer == 1 ? game.Player2Card1.Value : (int?)null);
        CreateCard(1, game.Player2Card2.Value);
    }

    // =========================
    // CREATE CARD
    // =========================

    private void CreateCard(int ownerPlayer, int? visibleValue)
    {
        if (cardPrefab == null)
        {
            Debug.LogError("Card Prefab is not assigned!");
            return;
        }

        Transform spawnPoint =
            ownerPlayer == 0
                ? player1CardsPoint
                : player2CardsPoint;

        if (spawnPoint == null)
        {
            Debug.LogError(
                "Spawn Point missing for Player " +
                (ownerPlayer + 1)
            );

            return;
        }

        List<GameObject> cards =
            ownerPlayer == 0
                ? player1VisualCards
                : player2VisualCards;

        int cardIndex = cards.Count;

        Vector3 position =
            spawnPoint.position +
            spawnPoint.right * (cardIndex * cardSpacing);

        GameObject card = Instantiate(
            cardPrefab,
            position,
            spawnPoint.rotation
        );

        card.name =
            "Player" +
            (ownerPlayer + 1) +
            "_Card_" +
            (cardIndex + 1);

        // Preserve card clicking
        CardClick cardClick = card.GetComponent<CardClick>();

        if (cardClick != null)
        {
            cardClick.Setup(ownerPlayer);
        }
        else
        {
            Debug.LogWarning(
                "CardClick component missing from Card Prefab!"
            );
        }

        TMP_Text numberText =
            card.GetComponentInChildren<TMP_Text>();

        if (numberText != null)
        {
            numberText.text =
                visibleValue?.ToString() ?? "?";
        }
        else
        {
            Debug.LogWarning(
                "NumberText missing from Card Prefab!"
            );
        }

        cards.Add(card);

        Debug.Log(
            "Created card for Player " +
            (ownerPlayer + 1) +
            " | Card #" + cards.Count +
            " | Hidden locally: " + !visibleValue.HasValue
        );
    }

    // =========================
    // CLEAR
    // =========================

    private void ResetVisuals()
    {
        if (visualRound >= 0)
            ClearAllCards();

        visualRound = -1;
        visualLocalPlayer = -1;
        previousP1Count = 0;
        previousP2Count = 0;
    }

    private void ClearAllCards()
    {
        foreach (GameObject card in player1VisualCards)
        {
            if (card != null)
            {
                card.SetActive(false);
                Destroy(card);
            }
        }

        foreach (GameObject card in player2VisualCards)
        {
            if (card != null)
            {
                card.SetActive(false);
                Destroy(card);
            }
        }

        player1VisualCards.Clear();
        player2VisualCards.Clear();
    }

    private void OnDestroy()
    {
        ClearAllCards();
    }
}
