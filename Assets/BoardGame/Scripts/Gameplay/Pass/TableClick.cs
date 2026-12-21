using System.Collections.Generic;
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

        HandleTableClick(mouse.position.ReadValue());
    }

    private void HandleTableClick(Vector2 position)
    {
        BoardGameManager game = BoardGameManager.Instance;
        if (game == null || !game.IsSpawned || !game.GameStarted.Value ||
            !game.TargetSelected.Value || !game.IsMyTurn() ||
            game.ShopOpen.Value || game.IsLocalPlayerBlocked())
            return;

        if (IsPointerOverUI(position))
            return;

        Camera camera = Camera.main;
        if (camera == null)
            return;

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

    public static bool IsPointerOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = position;

        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        return hits.Count > 0;
    }
}
