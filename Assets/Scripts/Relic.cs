using UnityEngine;

public class Relic : MonoBehaviour
{
    public void Collect()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddRelic();
        }

        if (AudioManager.Instance != null &&
            AudioManager.Instance.relicCollect != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.relicCollect);
        }

        gameObject.SetActive(false);
    }
}