using UnityEngine;
using Unity.Netcode;
using TMPro;

public class RoomPlayersUI : MonoBehaviour
{
    [Header("Host")]
    [SerializeField] private TMP_Text hostNameText;
    [SerializeField] private GameObject hostReady;
    [SerializeField] private GameObject hostNotReady;
    [SerializeField] private GameObject hostWaiting;

    [Header("Client")]
    [SerializeField] private TMP_Text clientNameText;
    [SerializeField] private GameObject clientReady;
    [SerializeField] private GameObject clientNotReady;
    [SerializeField] private GameObject clientWaiting;

    private void OnEnable()
    {
        RefreshPlayers();
    }

    private void Update()
    {
        RefreshPlayers();
    }

    private void RefreshPlayers()
    {
        NetworkManager network = NetworkManager.Singleton;
        LobbyReadyManager manager = LobbyReadyManager.Instance;

        bool connected =
            network != null &&
            network.IsConnectedClient;

        bool managerReady =
            manager != null &&
            manager.IsSpawned;

        bool hostConnected = connected;

        bool clientConnected =
            connected &&
            network.ConnectedClientsIds.Count >= 2;

        string hostName = managerReady
            ? manager.hostName.Value.ToString()
            : "";

        string clientName = managerReady
            ? manager.clientName.Value.ToString()
            : "";

        bool isHostReady =
            managerReady && manager.hostReady.Value;

        bool isClientReady =
            managerReady && manager.clientReady.Value;

        if (hostNameText != null)
        {
            hostNameText.text =
                hostConnected &&
                !string.IsNullOrWhiteSpace(hostName)
                ? hostName
                : "None";
        }

        if (clientNameText != null)
        {
            clientNameText.text =
                clientConnected &&
                !string.IsNullOrWhiteSpace(clientName)
                ? clientName
                : "None";
        }

        SetPlayerState(
            hostConnected,
            isHostReady,
            hostReady,
            hostNotReady,
            hostWaiting
        );

        SetPlayerState(
            clientConnected,
            isClientReady,
            clientReady,
            clientNotReady,
            clientWaiting
        );
    }

    private void SetPlayerState(
        bool connected,
        bool ready,
        GameObject readyObject,
        GameObject notReadyObject,
        GameObject waitingObject)
    {
        if (readyObject != null)
            readyObject.SetActive(connected && ready);

        if (notReadyObject != null)
            notReadyObject.SetActive(connected && !ready);

        if (waitingObject != null)
            waitingObject.SetActive(!connected);
    }
}