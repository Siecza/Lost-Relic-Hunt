using UnityEngine;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public Camera playerCamera;
    public float interactRadius = 3f;
    [Range(-1f, 1f)]
    public float viewDotThreshold = 0.1f;
    public TMP_Text interactPrompt;

    private Relic currentRelic;

    void Update()
    {
        FindRelicInRange();
        HandleInput();
    }

    void FindRelicInRange()
    {
        currentRelic = null;

        if (interactPrompt != null)
            interactPrompt.gameObject.SetActive(false);

        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius);

        float bestScore = viewDotThreshold;
        float bestDist  = float.MaxValue;

        foreach (var hit in hits)
        {
            Relic relic = hit.GetComponent<Relic>() ??
                          hit.GetComponentInParent<Relic>();

            if (relic == null) 
                continue;

            Vector3 dirToRelic = (hit.transform.position - playerCamera.transform.position).normalized;
            float dot = Vector3.Dot(playerCamera.transform.forward, dirToRelic);

            if (dot < viewDotThreshold)
                continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);

            if (dot > bestScore || (Mathf.Approximately(dot, bestScore) && dist < bestDist))
            {
                bestScore = dot;
                bestDist  = dist;
                currentRelic = relic;
            }
        }

        if (currentRelic != null && interactPrompt != null)
        {
            interactPrompt.text = "Press [E] to Collect Relic";
            interactPrompt.gameObject.SetActive(true);
        }
    }

    void HandleInput()
    {
        if (currentRelic == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            currentRelic.Collect();

            if (interactPrompt != null)
                interactPrompt.gameObject.SetActive(false);

            currentRelic = null;
        }
    }
}