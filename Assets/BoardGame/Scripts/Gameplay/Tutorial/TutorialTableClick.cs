
using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialTableClick : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorial;
    [SerializeField] private Collider tableCollider;

    public void Setup(TutorialManager manager)
    {
        tutorial = manager;
    }

    private void Awake()
    {
        if (tutorial == null)
            tutorial = FindFirstObjectByType<TutorialManager>();
    }

    private void Update()
    {
        if (tutorial == null || tableCollider == null ||
            Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        HandleTableClick(Mouse.current.position.ReadValue());
    }

    private void HandleTableClick(Vector2 pointerPosition)
    {
        if (TableClick.IsPointerOverUI(pointerPosition))
            return;

        Camera cam = Camera.main;

        if (cam == null)
            return;

        if (!cam.pixelRect.Contains(pointerPosition))
            return;

        Ray ray = cam.ScreenPointToRay(pointerPosition);

        if (!tableCollider.Raycast(ray, out _, cam.farClipPlane))
            return;

        // Cards handle their own clicks, including trigger colliders.
        foreach (RaycastHit hit in Physics.RaycastAll(
            ray, cam.farClipPlane, ~0, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.GetComponentInParent<TutorialCardClick>() != null ||
                hit.collider.GetComponentInParent<TutorialSkillCardClick>() != null ||
                hit.collider.GetComponentInParent<TutorialDeckClick>() != null)
                return;
        }

        tutorial.PassTurn();
    }
}
