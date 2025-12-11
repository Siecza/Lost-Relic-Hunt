using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("SFX")]
    public AudioSource uiClick;
    public AudioSource punch;
    public AudioSource playerHurt;
    public AudioSource playerDeath;
    public AudioSource relicCollect;
    public AudioSource potionDrink;
    public AudioSource ghostAttack;
    public AudioSource ghostMove;
    public AudioSource ghostDeath;
    public AudioSource walking;
    public AudioSource running;

    [Header("Music")]
    public AudioSource backgroundMusic;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Play(AudioSource source)
    {
        if (source != null)
            source.Play();
    }
}