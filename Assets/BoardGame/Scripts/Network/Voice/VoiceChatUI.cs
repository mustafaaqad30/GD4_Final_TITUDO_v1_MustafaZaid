using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VoiceChatUI : MonoBehaviour
{
    [Header("Voice Buttons")]
    [SerializeField] private Button microphoneButton;
    [SerializeField] private Button muteOpponentButton;

    [Header("Button Labels")]
    [SerializeField] private TMP_Text microphoneText;
    [SerializeField] private TMP_Text muteOpponentText;

    [Header("Button Colors")]
    [SerializeField] private Color activeColor =
        new Color32(94, 88, 157, 255);

    [SerializeField] private Color inactiveColor =
        new Color32(130, 128, 158, 255);

    private GameVoiceChat voiceChat;

    private void Start()
    {
        if (microphoneButton != null)
        {
            microphoneButton.transition =
                Selectable.Transition.None;

            microphoneButton.onClick.AddListener(
                ToggleMicrophone);
        }

        if (muteOpponentButton != null)
        {
            muteOpponentButton.transition =
                Selectable.Transition.None;

            muteOpponentButton.onClick.AddListener(
                ToggleOpponentMute);
        }

        FindVoiceChat();
        UpdateUI();
    }

    private void Update()
    {
        if (voiceChat == null)
            FindVoiceChat();

        UpdateUI();
    }

    private void FindVoiceChat()
    {
        voiceChat = GameVoiceChat.Instance;
    }

    private void ToggleMicrophone()
    {
        if (voiceChat == null ||
            !GameVoiceChat.VoiceChatEnabled ||
            !voiceChat.IsConnected)
            return;

        voiceChat.ToggleMicrophone();
        UpdateUI();
    }

    private void ToggleOpponentMute()
    {
        if (voiceChat == null ||
            !GameVoiceChat.VoiceChatEnabled ||
            !voiceChat.IsConnected)
            return;

        voiceChat.ToggleOpponentMute();
        UpdateUI();
    }

    private void UpdateUI()
    {
        bool voiceEnabled =
            GameVoiceChat.VoiceChatEnabled;

        bool connected =
            voiceChat != null &&
            voiceChat.IsConnected &&
            voiceEnabled;

        bool micOn =
            connected && voiceChat.MicrophoneEnabled;

        bool opponentMuted =
            connected && voiceChat.OpponentMuted;

        if (microphoneButton != null)
        {
            microphoneButton.interactable = connected;

            SetButtonColor(microphoneButton, micOn);
        }

        if (muteOpponentButton != null)
        {
            muteOpponentButton.interactable = connected;

            SetButtonColor(muteOpponentButton, opponentMuted);
        }

        if (microphoneText != null)
        {
            microphoneText.text =
                micOn ? "MIC ON" : "MIC OFF";
        }

        if (muteOpponentText != null)
        {
            muteOpponentText.text = !voiceEnabled
                ? "VOICE OFF"
                : opponentMuted
                    ? "UNMUTE"
                    : "MUTE";
        }
    }

    private void SetButtonColor(Button button, bool active)
    {
        if (button.targetGraphic != null)
        {
            button.targetGraphic.color =
                active ? activeColor : inactiveColor;
        }
    }

    private void OnDestroy()
    {
        if (microphoneButton != null)
        {
            microphoneButton.onClick.RemoveListener(
                ToggleMicrophone);
        }

        if (muteOpponentButton != null)
        {
            muteOpponentButton.onClick.RemoveListener(
                ToggleOpponentMute);
        }
    }
}