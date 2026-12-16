
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class OnlinePlayerCamera : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera playerCamera;

    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity = 0.16f;
    [SerializeField] private float lookSmoothness = 22f;

    [Header("Rotation Limits")]
    [SerializeField] private float maxLookAngle = 84f;
    [SerializeField] private float maxUpAngle = 35f;
    [SerializeField] private float maxHorizontalAngle = 60f;

    [Header("UI")]
    [SerializeField] private GameObject skillShopPanel;

    private readonly BoardCameraLook look = new BoardCameraLook();

    private bool isLocalPlayerCamera = false;
    private bool setupComplete = false;
    private bool externalCameraLock = false;

    private void Start()
    {
        if (playerCamera != null)
        {
            playerCamera.enabled = false;

            AudioListener listener =
                playerCamera.GetComponent<AudioListener>();

            if (listener != null)
                listener.enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (!setupComplete)
        {
            TrySetupCamera();
            return;
        }

        if (!isLocalPlayerCamera || playerCamera == null)
            return;

        BoardGameManager game = BoardGameManager.Instance;
        if (game == null || !game.TargetSelected.Value ||
            externalCameraLock ||
            (skillShopPanel != null && skillShopPanel.activeInHierarchy))
        {
            look.Stop();
            return;
        }

        look.Update(
            playerCamera, mouseSensitivity, lookSmoothness,
            maxHorizontalAngle, maxUpAngle, maxLookAngle
        );
    }

    private void TrySetupCamera()
    {
        if (BoardGameManager.Instance == null)
            return;

        int localPlayer =
            BoardGameManager.Instance.GetLocalPlayerNumber();

        if (localPlayer == -1)
            return;

        bool thisIsPlayer1 =
            gameObject.name == "Player1" ||
            gameObject.name == "Player 1";

        bool thisIsPlayer2 =
            gameObject.name == "Player2" ||
            gameObject.name == "Player 2";

        isLocalPlayerCamera =
            (localPlayer == 0 && thisIsPlayer1) ||
            (localPlayer == 1 && thisIsPlayer2);

        if (playerCamera != null)
        {
            playerCamera.enabled = isLocalPlayerCamera;

            AudioListener listener =
                playerCamera.GetComponent<AudioListener>();

            if (listener != null)
                listener.enabled = isLocalPlayerCamera;
        }

        setupComplete = true;

        if (!isLocalPlayerCamera || playerCamera == null)
            return;

        look.Initialize(playerCamera.transform);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log(
            "Local camera activated for Player " +
            (localPlayer + 1)
        );
    }

    public void SetCameraLocked(bool locked)
    {
        externalCameraLock = locked;
        if (locked)
            look.Stop();
    }

    public void ResetCameraView()
    {
        if (isLocalPlayerCamera && playerCamera != null)
            look.ResetView(playerCamera.transform);
    }

    private void OnDisable()
    {
        look.Stop();
    }
}

internal sealed class BoardCameraLook
{
    private float baseYaw;
    private float basePitch;
    private float targetYaw;
    private float targetPitch;
    private float smoothYaw;
    private float smoothPitch;
    private bool isLooking;

    public void Initialize(Transform cameraTransform)
    {
        Vector3 angles = cameraTransform.localEulerAngles;
        baseYaw = angles.y;
        basePitch = Mathf.DeltaAngle(0f, angles.x);
        ResetView(cameraTransform);
    }

    public void ResetView(Transform cameraTransform)
    {
        targetYaw = smoothYaw = 0f;
        targetPitch = smoothPitch = basePitch;
        ApplyRotation(cameraTransform);
    }

    public void Update(
        Camera camera, float sensitivity, float smoothness,
        float maxYaw, float maxUp, float maxDown)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            Stop();
            return;
        }

        if (isLooking && (!mouse.rightButton.isPressed ||
            Cursor.lockState != CursorLockMode.Locked))
        {
            ReleaseCursor();
        }

        // Keep the pointer free for cards and UI between look gestures.
        if (!isLooking && mouse.rightButton.wasPressedThisFrame &&
            camera.pixelRect.Contains(mouse.position.ReadValue()) &&
            (EventSystem.current == null ||
             !EventSystem.current.IsPointerOverGameObject()))
        {
            isLooking = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            return;
        }

        if (isLooking)
        {
            Vector2 delta = mouse.delta.ReadValue();
            float speed = sensitivity * MouseSensitivitySettings.SensitivityMultiplier;
            targetYaw = Mathf.Clamp(
                targetYaw + delta.x * speed * InvertMouseXSettings.Direction,
                -maxYaw, maxYaw
            );
            targetPitch = Mathf.Clamp(
                targetPitch - delta.y * speed * InvertMouseYSettings.Direction,
                -maxUp, maxDown
            );
        }

        float blend = CameraSmoothingSettings.IsEnabled
            ? 1f - Mathf.Exp(-smoothness *
                CameraSmoothingStrengthSettings.SmoothnessMultiplier *
                Time.unscaledDeltaTime)
            : 1f;

        smoothYaw = Mathf.Lerp(smoothYaw, targetYaw, blend);
        smoothPitch = Mathf.Lerp(smoothPitch, targetPitch, blend);
        ApplyRotation(camera.transform);
    }

    public void Stop()
    {
        ReleaseCursor();
        targetYaw = smoothYaw;
        targetPitch = smoothPitch;
    }

    private void ReleaseCursor()
    {
        if (!isLooking)
            return;

        isLooking = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ApplyRotation(Transform cameraTransform)
    {
        cameraTransform.localRotation = Quaternion.Euler(
            smoothPitch, baseYaw + smoothYaw, 0f
        );
    }
}
