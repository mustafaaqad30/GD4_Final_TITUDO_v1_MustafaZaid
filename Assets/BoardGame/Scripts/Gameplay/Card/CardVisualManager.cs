using UnityEngine;
using System.Collections.Generic;

public class CardVisualManager : MonoBehaviour
{
    [Header("Card Designs")]
    [SerializeField] private CardDesigns cardDesigns;

    [Header("Card Prefab")]
    [SerializeField] private GameObject cardPrefab;

    [Header("Card Points")]
    [SerializeField] private Transform player1CardsPoint;
    [SerializeField] private Transform player2CardsPoint;

    [Header("Card Layout")]
    [SerializeField] private float cardSpacing = 0.36f;

    private readonly List<GameObject> player1VisualCards = new();
    private readonly List<GameObject> player2VisualCards = new();

    private int visualRound = -1;
    private int visualLocalPlayer = -1;

    private int previousP1Count;
    private int previousP2Count;

    private void Update()
    {
        BoardGameManager game = BoardGameManager.Instance;

        if (game == null || !game.IsSpawned ||
            !game.GameStarted.Value ||
            !game.TargetSelected.Value)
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

        if (visualRound != round ||
            visualLocalPlayer != localPlayer)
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

            return;
        }

        if (game.Player1CardCount.Value > previousP1Count)
        {
            int cardsAdded =
                game.Player1CardCount.Value - previousP1Count;

            for (int i = 0; i < cardsAdded; i++)
            {
                CreateCard(0, game.Player1LastCard.Value);
            }

            previousP1Count = game.Player1CardCount.Value;
        }

        if (game.Player2CardCount.Value > previousP2Count)
        {
            int cardsAdded =
                game.Player2CardCount.Value - previousP2Count;

            for (int i = 0; i < cardsAdded; i++)
            {
                CreateCard(1, game.Player2LastCard.Value);
            }

            previousP2Count = game.Player2CardCount.Value;
        }
    }

    private void CreateStartingCards(
        BoardGameManager game, int localPlayer)
    {
        CreateCard(0, localPlayer == 0
            ? game.Player1Card1.Value : (int?)null);

        CreateCard(0, game.Player1Card2.Value);

        CreateCard(1, localPlayer == 1
            ? game.Player2Card1.Value : (int?)null);

        CreateCard(1, game.Player2Card2.Value);
    }

    private void CreateCard(
        int ownerPlayer, int? visibleValue)
    {
        GameObject designPrefab = null;

        if (cardDesigns != null)
        {
            designPrefab = visibleValue.HasValue
                ? cardDesigns.GetNumberCard(visibleValue.Value)
                : cardDesigns.hiddenCard;
        }

        if (cardPrefab == null)
        {
            Debug.LogError("Card Prefab is not assigned!");
            return;
        }

        Transform spawnPoint = ownerPlayer == 0
            ? player1CardsPoint
            : player2CardsPoint;

        if (spawnPoint == null)
            return;

        List<GameObject> cards = ownerPlayer == 0
            ? player1VisualCards
            : player2VisualCards;

        int cardIndex = cards.Count;

        Vector3 position = GetCardPosition(
            spawnPoint, cardIndex, cardIndex + 1, cardSpacing);

        GameObject card = Instantiate(
            cardPrefab,
            position,
            spawnPoint.rotation * Quaternion.Euler(0f, 90f, 0f)
        );

        card.name =
            "Player" + (ownerPlayer + 1) +
            "_Card_" + (cardIndex + 1);

        CardClick cardClick = card.GetComponent<CardClick>();

        if (cardClick == null)
            cardClick = card.AddComponent<CardClick>();

        cardClick.Setup(ownerPlayer);

        CardDesigns.ShowCard(card, designPrefab,
            visibleValue?.ToString() ?? "?", true);

        cards.Add(card);

        for (int i = 0; i < cards.Count; i++)
        {
            cards[i].transform.position = GetCardPosition(
                spawnPoint, i, cards.Count, cardSpacing);
        }
    }

    public static float GetCenteredOffset(int index, int count,
        float spacing, float rowWidth)
    {
        float step = Mathf.Min(spacing, rowWidth / Mathf.Max(1, count - 1));
        return (index - (count - 1) * 0.5f) * step;
    }

    public static Vector3 GetCardPosition(Transform point, int index, int count,
        float spacing)
    {
        return point.position + point.right *
            GetCenteredOffset(index, count, spacing, 4.6f);
    }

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
