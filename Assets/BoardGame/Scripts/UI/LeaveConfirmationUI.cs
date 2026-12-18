using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class LeaveConfirmationUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject leaveConfirmationPanel;
    [SerializeField] private GameObject roomPanel;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private GameObject lobbyPanel;

    [Header("Buttons")]
    [SerializeField] private Button leaveButton;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private RelayConnectionManager relayManager;
    private bool isLeaving;

    private void Start()
    {
        leaveConfirmationPanel.SetActive(false);

        leaveButton.onClick.AddListener(OpenConfirmation);
        yesButton.onClick.AddListener(ConfirmLeave);
        noButton.onClick.AddListener(CloseConfirmation);
    }

    private void OpenConfirmation()
    {
        if (isLeaving)
            return;

        leaveConfirmationPanel.SetActive(true);
        leaveConfirmationPanel.transform.SetAsLastSibling();
    }

    private void CloseConfirmation()
    {
        if (isLeaving)
            return;

        leaveConfirmationPanel.SetActive(false);
    }

    private async void ConfirmLeave()
    {
        if (isLeaving)
            return;

        relayManager = RelayConnectionManager.Instance;

        if (relayManager == null)
        {
            Debug.LogError("RelayConnectionManager missing.");
            return;
        }

        isLeaving = true;

        leaveConfirmationPanel.SetActive(false);
        roomPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        loadingPanel.SetActive(true);

        bool left = await relayManager.LeaveRoomAsync();
        if (this == null)
            return;

        isLeaving = false;
        NetworkManager network = NetworkManager.Singleton;
        bool stillConnected = !left &&
            network != null && network.IsConnectedClient;

        if (!stillConnected && TryGetComponent(out LobbyUI lobbyUI))
            lobbyUI.ResetRoomState();

        leaveConfirmationPanel.SetActive(false);
        roomPanel.SetActive(stillConnected);
        loadingPanel.SetActive(false);
        lobbyPanel.SetActive(!stillConnected);

        if (!left)
            Debug.LogWarning(relayManager.Status);
    }

    private void OnDestroy()
    {
        if (leaveButton != null)
            leaveButton.onClick.RemoveListener(OpenConfirmation);

        if (yesButton != null)
            yesButton.onClick.RemoveListener(ConfirmLeave);

        if (noButton != null)
            noButton.onClick.RemoveListener(CloseConfirmation);

    }
}
