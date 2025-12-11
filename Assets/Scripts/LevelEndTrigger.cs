using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEndTrigger : MonoBehaviour
{
    [Header("Scene Transition")]
    [SerializeField] private string endSceneName = "EndGame";
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeDuration = 1f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        StartCoroutine(FadeAndLoad());
    }

    private IEnumerator FadeAndLoad()
    {
        Time.timeScale = 1f;

        if (fadeCanvas != null)
        {
            fadeCanvas.gameObject.SetActive(true);

            float t = 0f;
            fadeCanvas.alpha = 0f;

            while (t < fadeDuration)
            {
                t += Time.unscaledDeltaTime;
                float progress = Mathf.Clamp01(t / fadeDuration);
                fadeCanvas.alpha = progress;
                yield return null;
            }
        }

        SceneManager.LoadScene(endSceneName);
    }
}