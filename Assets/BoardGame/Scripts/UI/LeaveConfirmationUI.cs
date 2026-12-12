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

    private void ConfirmLeave()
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

        relayManager.OnStatusChanged += OnLeaveStatusChanged;

        leaveConfirmationPanel.SetActive(false);
        roomPanel.SetActive(false);
        lobbyPanel.SetActive(false);
        loadingPanel.SetActive(true);

        relayManager.LeaveRoom();
    }

    private void OnLeaveStatusChanged(string status)
    {
        if (!isLeaving)
            return;

        if (status == "Not connected")
        {
            FinishLeaving();
        }
        else if (
            status.Contains("failed") ||
            status.Contains("timed out") ||
            status.Contains("Please wait"))
        {
            isLeaving = false;

            relayManager.OnStatusChanged -= OnLeaveStatusChanged;

            NetworkManager network = NetworkManager.Singleton;

            bool stillConnected =
                network != null && network.IsConnectedClient;

            loadingPanel.SetActive(false);
            roomPanel.SetActive(stillConnected);
            lobbyPanel.SetActive(!stillConnected);

            Debug.LogWarning(status);
        }
    }

    private void FinishLeaving()
    {
        isLeaving = false;

        relayManager.OnStatusChanged -= OnLeaveStatusChanged;

        leaveConfirmationPanel.SetActive(false);
        roomPanel.SetActive(false);
        loadingPanel.SetActive(false);
        lobbyPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (leaveButton != null)
            leaveButton.onClick.RemoveListener(OpenConfirmation);

        if (yesButton != null)
            yesButton.onClick.RemoveListener(ConfirmLeave);

        if (noButton != null)
            noButton.onClick.RemoveListener(CloseConfirmation);

        if (relayManager != null)
            relayManager.OnStatusChanged -= OnLeaveStatusChanged;
    }
}