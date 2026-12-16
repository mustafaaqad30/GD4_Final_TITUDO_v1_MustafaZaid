
using UnityEngine;

public class TutorialCameraController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    [Header("Camera Movement")]
    [SerializeField] private float sensitivity = 0.16f;
    [SerializeField] private float smoothness = 22f;
    [SerializeField] private float maxHorizontalAngle = 60f;
    [SerializeField] private float maxVerticalAngle = 84f;
    [SerializeField] private float maxUpAngle = 35f;
    [SerializeField] private GameObject skillShopPanel;

    private readonly BoardCameraLook look = new BoardCameraLook();

    private void Start()
    {
        if (playerCamera != null)
        {
            playerCamera.enabled = true;

            AudioListener listener =
                playerCamera.GetComponent<AudioListener>();

            if (listener != null)
                listener.enabled = true;

            look.Initialize(playerCamera.transform);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void LateUpdate()
    {
        if (playerCamera == null)
            return;

        if (skillShopPanel != null && skillShopPanel.activeInHierarchy)
        {
            look.Stop();
            return;
        }

        look.Update(
            playerCamera, sensitivity, smoothness,
            maxHorizontalAngle, maxUpAngle, maxVerticalAngle
        );
    }

    private void OnDisable()
    {
        look.Stop();
    }
}
