using UnityEngine;
using TMPro;
using System.Collections;

public class HealthPotion : MonoBehaviour
{
    [Header("Potion Settings")]
    public float healAmount = 30f;

    [Header("UI Prompt")]
    public GameObject potionPrompt;
    public TextMeshProUGUI promptText;

    private PlayerHealth playerHealth;
    private bool playerInside = false;

    private string defaultPrompt = "Press [E] to use potion";

    void Start()
    {
        if (potionPrompt != null)
            potionPrompt.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
        playerHealth = other.GetComponent<PlayerHealth>();

        if (potionPrompt != null && promptText != null)
        {
            potionPrompt.SetActive(true);
            promptText.text = defaultPrompt;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        if (potionPrompt != null)
            potionPrompt.SetActive(false);
    }

    void Update()
    {
        if (!playerInside || playerHealth == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (playerHealth.currentHealth >= playerHealth.maxHealth)
            {
                if (potionPrompt != null && promptText != null)
                {
                    potionPrompt.SetActive(true);
                    promptText.text = "Health is already full!";
                    StartCoroutine(HidePromptOnly());
                }
                return;
            }

            float healValue = Mathf.Min(healAmount, playerHealth.maxHealth - playerHealth.currentHealth);
            playerHealth.Heal(healValue);

            if (potionPrompt != null && promptText != null)
            {
                potionPrompt.SetActive(true);
                promptText.text = "Potion consumed!";
            }

            StartCoroutine(HidePromptAndDestroy());
        }
    }

    IEnumerator HidePromptOnly()
    {
        yield return new WaitForSeconds(1f);

        if (potionPrompt != null)
            potionPrompt.SetActive(false);

        if (promptText != null)
            promptText.text = defaultPrompt;
    }

    IEnumerator HidePromptAndDestroy()
    {
        yield return new WaitForSeconds(1f);

        if (potionPrompt != null)
            potionPrompt.SetActive(false);

        Destroy(gameObject);
    }
}