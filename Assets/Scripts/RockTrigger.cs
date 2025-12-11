using UnityEngine;

public class RockDropTrigger : MonoBehaviour
{
    public Rigidbody[] rocksToDrop;
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;

        foreach (var rb in rocksToDrop)
        {
            if (rb == null) continue;
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}