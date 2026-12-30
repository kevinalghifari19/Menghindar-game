using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioClip bgmClip;
    public AudioClip explosionClip;
    public AudioClip clickClip;
    public AudioClip hoverClip; 
    public AudioClip gameOverClip; 
    [Range(0f, 1f)] public float bgmVolume = 0.4f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private AudioSource bgmSource;
    private AudioSource sfxSource;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Start()
    {
        if (bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }

    }

    public void PlayExplosion()
    {
        if (explosionClip != null) sfxSource.PlayOneShot(explosionClip, sfxVolume);
    }

    public void PlayClick()
    {
        if (clickClip != null) sfxSource.PlayOneShot(clickClip, sfxVolume);
    }

    public void PlayHover()
    {
        if (hoverClip != null) sfxSource.PlayOneShot(hoverClip, sfxVolume);
    }

    public void PlayGameOver()
    {
        if (gameOverClip != null) sfxSource.PlayOneShot(gameOverClip, sfxVolume);
    }
}