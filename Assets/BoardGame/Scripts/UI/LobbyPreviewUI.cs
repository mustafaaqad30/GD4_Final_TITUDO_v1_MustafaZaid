using UnityEngine;
using TMPro;

public class LobbyPreviewUI : MonoBehaviour
{
    [Header("Player Preview")]
    [SerializeField] private TMP_Text localPlayerNameText;
    [SerializeField] private TMP_Text emptyClientText;

#if UNITY_EDITOR
    [Header("Editor Testing")]
    [SerializeField] private string testPlayerName = "ShadowWalker122x";
#endif

    private void OnEnable()
    {
        string playerName = PlayerSession.PlayerName;

#if UNITY_EDITOR
        if (string.IsNullOrWhiteSpace(playerName))
            playerName = testPlayerName;
#endif

        if (localPlayerNameText != null)
        {
            localPlayerNameText.text =
                string.IsNullOrWhiteSpace(playerName)
                ? "None"
                : playerName;
        }

        if (emptyClientText != null)
            emptyClientText.text = "None";
    }
}