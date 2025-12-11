using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Image healthFill;

    [Header("Animation")]
    public Animator animator;

    [Header("Death Screen")]
    public GameObject deathPanel;
    public float deathPanelDelay = 1f;

    public bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthFill != null)
            healthFill.fillAmount = 1f;

        if (deathPanel != null)
            deathPanel.SetActive(false);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthFill != null)
            healthFill.fillAmount = currentHealth / maxHealth;

        if (animator != null)
            animator.SetTrigger("Hit");

        if (AudioManager.Instance != null &&
            AudioManager.Instance.playerHurt != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.playerHurt);
        }

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        if (healthFill != null)
            healthFill.fillAmount = currentHealth / maxHealth;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator != null)
            animator.SetBool("IsDead", true);

        if (AudioManager.Instance != null &&
            AudioManager.Instance.playerDeath != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.playerDeath);
        }

        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null)
            controller.enabled = false;

        if (AudioManager.Instance != null)
        {
            if (AudioManager.Instance.walking != null &&
                AudioManager.Instance.walking.isPlaying)
                AudioManager.Instance.walking.Stop();

            if (AudioManager.Instance.running != null &&
                AudioManager.Instance.running.isPlaying)
                AudioManager.Instance.running.Stop();
        }

        if (deathPanel != null)
            StartCoroutine(ShowDeathPanelAfterDelay());
    }

    private IEnumerator ShowDeathPanelAfterDelay()
    {
        yield return new WaitForSeconds(deathPanelDelay);

        Time.timeScale = 0f;
        deathPanel.SetActive(true);
    }
}