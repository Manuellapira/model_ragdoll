using UnityEngine;
using UnityEngine.InputSystem;

public sealed class MouseSelector : MonoBehaviour
{
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        var ragdoll = hit.collider.GetComponentInParent<RagdollController>();
        if (ragdoll == null) return;

        ragdoll.EnableRagdoll();
    }
}