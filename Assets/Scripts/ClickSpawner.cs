using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ClickSpawner : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference spawnAction;
    [SerializeField] private InputActionReference pointAction;

    [Header("Raycast")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float maxRayDistance = 500f;

    protected virtual void OnEnable()
    {
        spawnAction.action.Enable();
        pointAction.action.Enable();
    }

    protected virtual void Update()
    {
        if (spawnAction.action.WasPressedThisFrame())
        {
            TrySpawnAtPointer();
        }
    }

    protected void TrySpawnAtPointer()
    {
        if (TryGetPointerGroundHit(out RaycastHit hit))
        {
            spawn(hit.point);
        }
    }


    protected bool TryGetPointerGroundHit(out RaycastHit hit)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            hit = default;
            return false;
        }
        Ray ray = cam.ScreenPointToRay(pointAction.action.ReadValue<Vector2>());
        return Physics.Raycast(ray, out hit, maxRayDistance, groundMask);

    }
    protected abstract void spawn(Vector3 point);
}
