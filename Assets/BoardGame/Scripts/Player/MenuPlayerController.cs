using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MenuPlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject namePanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float gravity = -9.81f;

    [Header("Camera")]
    [SerializeField] private float mouseSensitivity = 0.08f;
    [SerializeField] private float maxLookAngle = 80f;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        bool uiOpen =
            IsPanelOpen(loginPanel) ||
            IsPanelOpen(namePanel) ||
            IsPanelOpen(settingsPanel);

        Cursor.lockState = uiOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = uiOpen;

        if (uiOpen)
            return;

        HandleMovement();
        HandleLook();
    }

    private bool IsPanelOpen(GameObject panel)
    {
        return panel != null && panel.activeInHierarchy;
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
            return;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;

        Vector3 movement =
            transform.right * x +
            transform.forward * z;

        movement = movement.normalized * moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;

        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    private void HandleLook()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float sensitivity = mouseSensitivity *
            MouseSensitivitySettings.SensitivityMultiplier;

        float mouseX = mouseDelta.x * sensitivity *
            InvertMouseXSettings.Direction;

        float mouseY = mouseDelta.y * sensitivity *
            InvertMouseYSettings.Direction;

        transform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        playerCamera.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}