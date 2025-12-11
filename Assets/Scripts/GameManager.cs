using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Relic Settings")]
    public int totalRelics = 3;
    public int collectedRelics = 0;

    [Header("UI")]
    public TMP_Text relicText;

    [Header("Popup Texts")]
    public GameObject relicPopup;
    public GameObject finalRelicPopup;

    public float popupDuration = 2f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        UpdateRelicUI();

        if (relicPopup != null) relicPopup.SetActive(false);
        if (finalRelicPopup != null) finalRelicPopup.SetActive(false);
    }

public void AddRelic()
{
    collectedRelics++;
    UpdateRelicUI();

    Debug.Log($"Relics collected: {collectedRelics}/{totalRelics}");

    if (collectedRelics < totalRelics)
    {
        if (relicPopup != null)
            StartCoroutine(ShowPopup(relicPopup));
    }
    else
    {
        Debug.Log("All relics collected!");
        if (finalRelicPopup != null)
            StartCoroutine(ShowPopup(finalRelicPopup));
    }
}

    void UpdateRelicUI()
    {
        if (relicText != null)
        {
            relicText.text = $"Relics: {collectedRelics}/{totalRelics}";
        }
    }

    IEnumerator ShowPopup(GameObject popup)
    {
        popup.SetActive(true);
        yield return new WaitForSeconds(popupDuration);
        popup.SetActive(false);
    }
}