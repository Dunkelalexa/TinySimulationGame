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
        spawnAction.action.Enable();            //the click
        pointAction.action.Enable();            //mouse position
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


    protected bool TryGetPointerGroundHit(out RaycastHit hit)           //raycast from the mouse to the ground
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
    protected abstract void spawn(Vector3 point);                       //it can be whatever the subclass decides
}
