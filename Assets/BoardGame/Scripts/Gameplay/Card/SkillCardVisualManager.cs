using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Unity.Netcode;

public class SkillCardVisualManager : MonoBehaviour
{
    [Header("Card Designs")]
    [SerializeField] private CardDesigns cardDesigns;

    [Header("Skill Card Prefab")]
    [SerializeField] private GameObject skillCardPrefab;

    [Header("Skill Card Holders")]
    [SerializeField] private Transform player1SkillsHolder;
    [SerializeField] private Transform player2SkillsHolder;

    [Header("Card Layout")]
    [SerializeField] private float cardSpacing = 0.85f;

    private readonly List<GameObject> player1Cards = new();
    private readonly List<GameObject> player2Cards = new();

    private readonly List<int> previousPlayer1Skills = new();
    private readonly List<int> previousPlayer2Skills = new();

    private void Update()
    {
        BoardGameManager game = BoardGameManager.Instance;

        if (game == null || !game.IsSpawned)
            return;

        int localPlayer = game.GetLocalPlayerNumber();

        if (localPlayer == -1)
            return;

        SyncSkills(
            game.Player1OwnedSkills,
            previousPlayer1Skills,
            player1Cards,
            player1SkillsHolder,
            0,
            localPlayer
        );

        SyncSkills(
            game.Player2OwnedSkills,
            previousPlayer2Skills,
            player2Cards,
            player2SkillsHolder,
            1,
            localPlayer
        );
    }

    private void SyncSkills(
        NetworkList<int> ownedSkills,
        List<int> previousSkills,
        List<GameObject> visualCards,
        Transform holder,
        int playerNumber,
        int localPlayer)
    {
        List<int> currentSkills = new();

        for (int i = 0; i < ownedSkills.Count; i++)
            currentSkills.Add(ownedSkills[i]);

        bool unchanged =
            currentSkills.Count == previousSkills.Count;

        if (unchanged)
        {
            for (int i = 0; i < currentSkills.Count; i++)
            {
                if (currentSkills[i] != previousSkills[i])
                {
                    unchanged = false;
                    break;
                }
            }
        }

        if (unchanged)
            return;

        if (holder == null || skillCardPrefab == null)
        {
            Debug.LogError("Missing Skill Prefab or Holder!");
            return;
        }

        foreach (GameObject card in visualCards)
        {
            if (card != null)
            {
                card.SetActive(false);
                Destroy(card);
            }
        }

        visualCards.Clear();

        for (int i = 0; i < currentSkills.Count; i++)
        {
            int skillId = currentSkills[i];

            GameObject card = Instantiate(
                skillCardPrefab,
                holder
            );

            card.transform.localPosition = Vector3.right *
                CardVisualManager.GetCenteredOffset(i, currentSkills.Count,
                    cardSpacing, 9.5f);

            card.transform.localRotation =
                Quaternion.identity;

            card.transform.localScale =
                skillCardPrefab.transform.localScale;

            card.name =
                "Player" + (playerNumber + 1) +
                "_Skill_" + i;

            SkillCardClick skillClick =
                card.GetComponent<SkillCardClick>();

            if (skillClick == null)
                skillClick = card.AddComponent<SkillCardClick>();

            skillClick.SetCardDesigns(cardDesigns);

            skillClick.Setup(
                playerNumber,
                i,
                skillId
            );

            visualCards.Add(card);
        }

        previousSkills.Clear();
        previousSkills.AddRange(currentSkills);
    }

    private void OnDestroy()
    {
        foreach (GameObject card in player1Cards)
        {
            if (card != null)
                Destroy(card);
        }

        foreach (GameObject card in player2Cards)
        {
            if (card != null)
                Destroy(card);
        }

        player1Cards.Clear();
        player2Cards.Clear();
    }
}