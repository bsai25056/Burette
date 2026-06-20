using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuretteDragController : MonoBehaviour
{
    [Header("Drag Settings")]
    public Camera dragCamera;
    public float maxClickDistance = 10f;
    public bool lockDepth = true;

    [Header("Movement Limits")]
    public bool constrainMovement = true;
    public Vector2 horizontalLimits = new Vector2(-1.2f, 1.2f);
    public Vector2 verticalLimits = new Vector2(-0.15f, 0.5f);

    private bool isDragging;
    private float dragScreenDepth;
    private float lockedWorldZ;
    private Vector3 grabOffset;

    public bool IsDragging => isDragging;

    private void Awake()
    {
        if (dragCamera == null)
            dragCamera = Camera.main;
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || dragCamera == null)
            return;

        Vector2 pointerPosition = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame && !IsPointerOverUI(mouse))
            BeginDrag(pointerPosition);

        if (isDragging && mouse.leftButton.isPressed)
            DragTo(pointerPosition);

        if (isDragging && mouse.leftButton.wasReleasedThisFrame)
            isDragging = false;
    }

    private bool IsPointerOverUI(Mouse mouse)
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject(mouse.deviceId);
    }

    private void BeginDrag(Vector2 pointerPosition)
    {
        Ray ray = dragCamera.ScreenPointToRay(pointerPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, maxClickDistance))
            return;

        if (hit.transform != transform && !hit.transform.IsChildOf(transform))
            return;

        isDragging = true;
        dragScreenDepth = dragCamera.WorldToScreenPoint(transform.position).z;
        lockedWorldZ = transform.position.z;

        Vector3 pointerWorld = dragCamera.ScreenToWorldPoint(
            new Vector3(pointerPosition.x, pointerPosition.y, dragScreenDepth));
        grabOffset = transform.position - pointerWorld;
    }

    private void DragTo(Vector2 pointerPosition)
    {
        Vector3 pointerWorld = dragCamera.ScreenToWorldPoint(
            new Vector3(pointerPosition.x, pointerPosition.y, dragScreenDepth));
        Vector3 targetPosition = pointerWorld + grabOffset;

        if (lockDepth)
            targetPosition.z = lockedWorldZ;

        if (constrainMovement)
        {
            targetPosition.x = Mathf.Clamp(
                targetPosition.x, horizontalLimits.x, horizontalLimits.y);
            targetPosition.y = Mathf.Clamp(
                targetPosition.y, verticalLimits.x, verticalLimits.y);
        }

        transform.position = targetPosition;
        Physics.SyncTransforms();
    }
}
