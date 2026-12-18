using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using TMPro;

public class LobbyUI : MonoBehaviour
{
    [Header("Room")]
    public TMP_InputField roomCodeInput;
    public TMP_Text roomCodeText;
    public TMP_Text connectionStatusText;

    [Header("Players")]
    public TMP_Text player1StatusText;
    public TMP_Text player2StatusText;

    [Header("Buttons")]
    public Button createRoomButton;
    public Button joinRoomButton;
    public Button readyButton;
    public Button startGameButton;

    [Header("Panels")]
    public GameObject lobbyPanel;
    public GameObject joinRoomPanel;
    public GameObject loadingPanel;
    public GameObject roomPanel;

    [Header("Navigation Buttons")]
    public Button openJoinRoomButton;
    public Button backButton;

    [Header("Error Messages")]
    public TMP_Text lobbyErrorText;
    public TMP_Text joinErrorText;

    [Header("Settings")]
    public string gameplaySceneName = "SampleScene";

    private RelayConnectionManager relayManager;
    private NetworkManager networkManager;
    private LobbyReadyManager readyManager;
    private NetworkSceneManager subscribedSceneManager;

    private bool localReady;
    private bool connectionPending;
    private bool gameStarting;

    private GameObject previousPanel;

    private void Start()
    {
        ShowPanel(loadingPanel);
        ClearErrors();

        if (openJoinRoomButton != null)
            openJoinRoomButton.onClick.AddListener(OpenJoinRoom);

        if (backButton != null)
            backButton.onClick.AddListener(BackToLobby);

        relayManager = RelayConnectionManager.Instance;
        networkManager = NetworkManager.Singleton;
        readyManager = LobbyReadyManager.Instance;

        if (relayManager == null || networkManager == null)
        {
            Debug.LogError(
                "[LobbyUI] NetworkManager or RelayConnectionManager missing."
            );

            ShowPanel(lobbyPanel);
            ShowError("Network services unavailable.", lobbyPanel);
            return;
        }

        relayManager.OnJoinCodeChanged += UpdateRoomCode;
        relayManager.OnStatusChanged += UpdateConnectionStatus;

        networkManager.OnClientConnectedCallback += OnClientConnected;
        networkManager.OnClientDisconnectCallback += OnClientDisconnected;
        networkManager.OnClientStopped += OnClientStopped;

        if (createRoomButton != null)
            createRoomButton.onClick.AddListener(CreateRoom);

        if (joinRoomButton != null)
            joinRoomButton.onClick.AddListener(JoinRoom);

        if (readyButton != null)
            readyButton.onClick.AddListener(ToggleReady);

        if (startGameButton != null)
            startGameButton.onClick.AddListener(StartGame);

        UpdateRoomCode(relayManager.JoinCode);
        UpdateConnectionStatus(relayManager.Status);

        RefreshUI();
        StartCoroutine(ShowInitialLoading());
    }

    private IEnumerator ShowInitialLoading()
    {
        yield return new WaitForSecondsRealtime(2f);

        if (!connectionPending && !gameStarting &&
            loadingPanel != null && loadingPanel.activeSelf)
        {
            ShowPanel(lobbyPanel);
        }
    }

    private void Update()
    {
        if (networkManager == null || relayManager == null)
            return;

        if (readyManager == null || !readyManager.IsSpawned)
            readyManager = LobbyReadyManager.Instance;

        SubscribeSceneEvents();

        TryOpenConnectedRoom();

        RefreshUI();
    }

    // =====================================
    // PANEL NAVIGATION
    // =====================================

    private void ShowPanel(GameObject targetPanel)
    {
        if (targetPanel == null)
        {
            Debug.LogError("[LobbyUI] Target panel is missing.");
            return;
        }

        if (lobbyPanel != null)
            lobbyPanel.SetActive(lobbyPanel == targetPanel);

        if (joinRoomPanel != null)
            joinRoomPanel.SetActive(joinRoomPanel == targetPanel);

        if (loadingPanel != null)
            loadingPanel.SetActive(loadingPanel == targetPanel);

        if (roomPanel != null)
            roomPanel.SetActive(roomPanel == targetPanel);
    }

    private void OpenJoinRoom()
    {
        if (!CanConnect())
            return;

        ClearErrors();
        ShowPanel(joinRoomPanel);
    }

    public void BackToMainMenu()
    {
        if (connectionPending || gameStarting)
            return;

        if (relayManager != null && !relayManager.CanConnect)
            return;

        if (networkManager != null &&
            (networkManager.IsListening ||
             networkManager.IsConnectedClient ||
             networkManager.ShutdownInProgress))
        {
            return;
        }

        SceneManager.LoadScene("MainMenu");
    }

    private void BackToLobby()
    {
        if (connectionPending || gameStarting)
            return;

        ClearErrors();
        ShowPanel(lobbyPanel);
    }

    private bool CanConnect()
    {
        return relayManager != null &&
               networkManager != null &&
               relayManager.CanConnect &&
               !connectionPending &&
               !gameStarting;
    }

    // =====================================
    // CREATE ROOM
    // =====================================

    public async void CreateRoom()
    {
        if (!CanConnect())
        {
            return;
        }

        localReady = false;
        connectionPending = true;

        previousPanel = lobbyPanel;

        ClearErrors();
        ShowPanel(loadingPanel);

        bool started = await relayManager.CreateRoomAsync();
        if (this == null)
            return;

        if (!started && connectionPending)
            ConnectionFailed(relayManager.Status);
        else
            TryOpenConnectedRoom();
    }

    // =====================================
    // JOIN ROOM
    // =====================================

    public async void JoinRoom()
    {
        if (!CanConnect() || roomCodeInput == null)
        {
            return;
        }

        string code = roomCodeInput.text
            .Trim()
            .ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(code))
        {
            ShowError(
                "Please enter a room code.",
                joinRoomPanel
            );

            return;
        }

        localReady = false;
        connectionPending = true;

        previousPanel = joinRoomPanel;

        ClearErrors();
        ShowPanel(loadingPanel);

        bool started = await relayManager.JoinRoomAsync(code);
        if (this == null)
            return;

        if (!started && connectionPending)
            ConnectionFailed(relayManager.Status);
        else
            TryOpenConnectedRoom();
    }

    // =====================================
    // CONNECTION SUCCESS / FAILURE
    // =====================================

    private void TryOpenConnectedRoom()
    {
        if (!connectionPending)
            return;

        if (networkManager == null || relayManager == null)
            return;

        if (relayManager.IsLeaving || relayManager.IsConnecting ||
            networkManager.ShutdownInProgress ||
            !networkManager.IsConnectedClient)
            return;

        if (string.IsNullOrEmpty(relayManager.JoinCode))
            return;

        connectionPending = false;
        previousPanel = null;

        UpdateRoomCode(relayManager.JoinCode);

        SubscribeSceneEvents();

        ShowPanel(roomPanel);

        RefreshUI();
    }

    private void ConnectionFailed(string message)
    {
        connectionPending = false;
        localReady = false;

        GameObject target = previousPanel != null
            ? previousPanel
            : lobbyPanel;

        previousPanel = null;
        gameStarting = false;
        ShowPanel(target);
        ShowError(message, target);

        Debug.LogWarning("[LobbyUI] " + message);
    }

    private void ShowError(
        string message,
        GameObject targetPanel)
    {
        TMP_Text errorText = targetPanel == joinRoomPanel
            ? joinErrorText
            : lobbyErrorText;

        if (errorText != null)
            errorText.text = message;

        Debug.LogWarning("[LobbyUI] " + message);
    }

    private void ClearErrors()
    {
        if (lobbyErrorText != null)
            lobbyErrorText.text = "";

        if (joinErrorText != null)
            joinErrorText.text = "";
    }

    // =====================================
    // READY
    // =====================================

    private void ToggleReady()
    {
        if (networkManager == null ||
            !networkManager.IsConnectedClient ||
            readyManager == null ||
            !readyManager.IsSpawned ||
            gameStarting)
        {
            return;
        }

        localReady = !localReady;

        readyManager.SetReady(localReady);

        RefreshUI();
    }

    // =====================================
    // START GAME
    // =====================================

    private void StartGame()
    {
        if (networkManager == null ||
            !networkManager.IsHost ||
            readyManager == null ||
            !readyManager.IsSpawned ||
            gameStarting)
        {
            return;
        }

        if (networkManager.ConnectedClients.Count != 2)
            return;

        if (!readyManager.hostReady.Value ||
            !readyManager.clientReady.Value)
        {
            return;
        }

        if (networkManager.SceneManager == null)
        {
            Debug.LogError(
                "[LobbyUI] Network SceneManager missing."
            );

            return;
        }

        gameStarting = true;

        ShowPanel(loadingPanel);

        Debug.Log("[LobbyUI] Starting game...");

        SceneEventProgressStatus result =
            networkManager.SceneManager.LoadScene(
                gameplaySceneName,
                LoadSceneMode.Single
            );

        if (result != SceneEventProgressStatus.Started)
        {
            gameStarting = false;

            ShowPanel(roomPanel);

            Debug.LogError(
                "[LobbyUI] Scene loading failed: " + result
            );
        }
    }

    // =====================================
    // NETWORK SCENE EVENTS
    // =====================================

    private void SubscribeSceneEvents()
    {
        if (networkManager == null)
            return;

        NetworkSceneManager current =
            networkManager.SceneManager;

        if (current == subscribedSceneManager)
            return;

        if (subscribedSceneManager != null)
        {
            subscribedSceneManager.OnSceneEvent -=
                OnNetworkSceneEvent;
        }

        subscribedSceneManager = current;

        if (subscribedSceneManager != null)
        {
            subscribedSceneManager.OnSceneEvent +=
                OnNetworkSceneEvent;
        }
    }

    private void OnNetworkSceneEvent(SceneEvent sceneEvent)
    {
        if (sceneEvent.SceneEventType != SceneEventType.Load)
            return;

        if (sceneEvent.SceneName != gameplaySceneName)
            return;

        gameStarting = true;

        ShowPanel(loadingPanel);
    }

    // =====================================
    // NETWORK CALLBACKS
    // =====================================

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log(
            "[LobbyUI] Client connected: " + clientId
        );

        SubscribeSceneEvents();

        TryOpenConnectedRoom();

        RefreshUI();
    }

    private void OnClientDisconnected(ulong clientId)
    {
        Debug.Log(
            "[LobbyUI] Client disconnected: " + clientId
        );

        RefreshUI();
    }

    private void OnClientStopped(bool wasHost)
    {
        if (relayManager != null && relayManager.IsLeaving)
            return;

        if (connectionPending)
        {
            ConnectionFailed("Unable to connect to the room.");
        }
        else
        {
            ResetRoomState();
            ShowPanel(lobbyPanel);
        }

        RefreshUI();
    }

    public void ResetRoomState()
    {
        connectionPending = false;
        gameStarting = false;
        localReady = false;
        previousPanel = null;
        readyManager = null;

        SubscribeSceneEvents();
        UpdateRoomCode("");
        ClearErrors();
        RefreshUI();
    }

    // =====================================
    // ROOM INFORMATION
    // =====================================

    private void UpdateRoomCode(string code)
    {
        if (roomCodeText != null)
        {
            roomCodeText.text =
                string.IsNullOrEmpty(code)
                ? "Room Code: ------"
                : "Room Code: " + code;
        }

        TryOpenConnectedRoom();
    }

    private void UpdateConnectionStatus(string status)
    {
        if (connectionStatusText != null)
            connectionStatusText.text = status;

        TryOpenConnectedRoom();
    }

    // =====================================
    // REFRESH UI
    // =====================================

    private void RefreshUI()
    {
        if (networkManager == null)
            return;

        bool connected =
            networkManager.IsConnectedClient;

        bool isHost =
            networkManager.IsHost;

        bool managerReady =
            readyManager != null &&
            readyManager.IsSpawned;

        bool hostReady =
            managerReady &&
            readyManager.hostReady.Value;

        bool clientReady =
            managerReady &&
            readyManager.clientReady.Value;

        string hostName = managerReady
            ? readyManager.hostName.Value.ToString()
            : "";

        string clientName = managerReady
            ? readyManager.clientName.Value.ToString()
            : "";

        if (string.IsNullOrWhiteSpace(hostName) ||
            hostName == "Waiting...")
        {
            hostName = "Player 1";
        }

        if (string.IsNullOrWhiteSpace(clientName) ||
            clientName == "Waiting...")
        {
            clientName = "Player 2";
        }

        int playerCount = connected
            ? networkManager.ConnectedClientsIds.Count
            : 0;

        bool hostConnected = connected;

        bool clientConnected =
            connected && playerCount >= 2;

        // HOST

        if (player1StatusText != null)
        {
            player1StatusText.text = hostConnected
                ? hostName +
                  (hostReady ? " - Ready" : " - Connected")
                : "Player 1: Waiting...";
        }

        // CLIENT

        if (player2StatusText != null)
        {
            player2StatusText.text = clientConnected
                ? clientName +
                  (clientReady ? " - Ready" : " - Connected")
                : "Player 2: Waiting...";
        }

        // READY BUTTON

        if (readyButton != null)
        {
            readyButton.interactable =
                connected &&
                managerReady &&
                !gameStarting;

            TMP_Text buttonText =
                readyButton.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text =
                    localReady ? "Not Ready" : "Ready";
            }
        }

        // START BUTTON

        if (startGameButton != null)
        {
            startGameButton.gameObject.SetActive(isHost);

            startGameButton.interactable =
                isHost &&
                playerCount == 2 &&
                hostReady &&
                clientReady &&
                !gameStarting;
        }

        // CONNECTION BUTTONS

        bool canConnect = CanConnect();

        if (createRoomButton != null)
            createRoomButton.interactable = canConnect;

        if (joinRoomButton != null)
            joinRoomButton.interactable = canConnect;

        if (openJoinRoomButton != null)
            openJoinRoomButton.interactable = canConnect;
    }

    // =====================================
    // CLEANUP
    // =====================================


    private void OnDestroy()
    {
        if (relayManager != null)
        {
            relayManager.OnJoinCodeChanged -= UpdateRoomCode;
            relayManager.OnStatusChanged -= UpdateConnectionStatus;
        }

        if (networkManager != null)
        {
            networkManager.OnClientConnectedCallback -=
                OnClientConnected;

            networkManager.OnClientDisconnectCallback -=
                OnClientDisconnected;

            networkManager.OnClientStopped -= OnClientStopped;
        }

        if (subscribedSceneManager != null)
        {
            subscribedSceneManager.OnSceneEvent -=
                OnNetworkSceneEvent;
        }

        if (createRoomButton != null)
            createRoomButton.onClick.RemoveListener(CreateRoom);

        if (joinRoomButton != null)
            joinRoomButton.onClick.RemoveListener(JoinRoom);

        if (readyButton != null)
            readyButton.onClick.RemoveListener(ToggleReady);

        if (startGameButton != null)
            startGameButton.onClick.RemoveListener(StartGame);

        if (openJoinRoomButton != null)
            openJoinRoomButton.onClick.RemoveListener(OpenJoinRoom);

        if (backButton != null)
            backButton.onClick.RemoveListener(BackToLobby);
    }
}
