using UnityEngine;
using UnityEngine.UI;

public class GhostHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 2;              // 2 punches to kill
    public int currentHealth;

    [Header("UI")]
    public Image healthFill;               // drag the Fill image from GhostHealthBar here

    GhostAI ghostAI;
    bool isDead = false;

    void Awake()
    {
        currentHealth = maxHealth;
        ghostAI = GetComponent<GhostAI>();

        if (healthFill != null)
            healthFill.fillAmount = 1f;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthFill != null)
            healthFill.fillAmount = (float)currentHealth / maxHealth;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // Let the AI handle the death animation + destroy
        if (ghostAI != null)
            ghostAI.Die();
        else
            Destroy(gameObject);
    }
}