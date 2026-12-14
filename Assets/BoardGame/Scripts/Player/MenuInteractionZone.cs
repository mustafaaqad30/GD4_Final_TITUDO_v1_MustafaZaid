using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class MenuInteractionZone : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject interactionText;

    [Header("Interaction")]
    [SerializeField] private UnityEvent onInteract;

    private bool playerInside;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<MenuPlayerController>() == null)
            return;

        playerInside = true;

        Debug.Log("[Interaction] Entered: " + gameObject.name);

        if (interactionText != null)
            interactionText.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<MenuPlayerController>() == null)
            return;

        playerInside = false;

        Debug.Log("[Interaction] Exited: " + gameObject.name);

        if (interactionText != null)
            interactionText.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside || Keyboard.current == null)
            return;

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (interactionText != null)
                interactionText.SetActive(false);

            return;
        }

        if (interactionText != null)
            interactionText.SetActive(true);

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("[Interaction] E pressed at: " + gameObject.name);

            if (interactionText != null)
                interactionText.SetActive(false);

            onInteract?.Invoke();
        }
    }
}