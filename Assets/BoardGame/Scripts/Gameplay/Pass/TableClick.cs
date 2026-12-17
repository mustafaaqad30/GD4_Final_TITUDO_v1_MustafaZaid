using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TableClick : MonoBehaviour
{
    [SerializeField] private Collider tableCollider;

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (tableCollider == null || mouse == null ||
            !mouse.leftButton.wasPressedThisFrame || mouse.rightButton.isPressed)
            return;

        BoardGameManager game = BoardGameManager.Instance;
        if (game == null || !game.IsSpawned || !game.GameStarted.Value ||
            !game.TargetSelected.Value || !game.IsMyTurn() ||
            game.ShopOpen.Value || game.IsLocalPlayerBlocked())
            return;

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        Camera camera = Camera.main;
        if (camera == null)
            return;

        Vector2 position = mouse.position.ReadValue();
        if (!camera.pixelRect.Contains(position))
            return;

        SkillDestroyerCamera skillCamera =
            camera.GetComponentInParent<SkillDestroyerCamera>();
        if (skillCamera != null && skillCamera.IsSelecting)
            return;

        Ray ray = camera.ScreenPointToRay(position);
        if (!tableCollider.Raycast(ray, out _, camera.farClipPlane))
            return;

        // Give number and skill cards priority when their ray also hits the table.
        foreach (RaycastHit hit in Physics.RaycastAll(
            ray, camera.farClipPlane, ~0, QueryTriggerInteraction.Collide))
        {
            if (hit.collider.GetComponentInParent<CardClick>() != null ||
                hit.collider.GetComponentInParent<SkillCardClick>() != null)
                return;
        }

        game.PassTurnRpc();
    }
}
