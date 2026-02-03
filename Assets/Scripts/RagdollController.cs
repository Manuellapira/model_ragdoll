using UnityEngine;

public sealed class RagdollController : MonoBehaviour
{
    private Animator animator;
    private Rigidbody[] boneRigidbodies;

    void Awake()
    {
        animator = GetComponent<Animator>();
        boneRigidbodies = GetComponentsInChildren<Rigidbody>();

        DisableRagdoll();
    }

    public void EnableRagdoll()
    {
        animator.enabled = false;

        foreach (var rb in boneRigidbodies)
        {
            if (rb.gameObject == gameObject) continue;

            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }

    private void DisableRagdoll()
    {
        foreach (var rb in boneRigidbodies)
        {
            if (rb.gameObject == gameObject) continue;

            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
}