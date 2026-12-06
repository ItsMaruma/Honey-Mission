using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    private float musicVolume = 0.1f;
    private float sfxVolume = 1f;

    [Header("SFX")]
    public AudioClip clickSound;
    public AudioClip tadamSound;

    [Header("Music")]
    public AudioClip backgroundMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Start()
    {
        if (musicSource != null) musicVolume = musicSource.volume;
        if (sfxSource != null) sfxVolume = sfxSource.volume;

        PlayMusic();
    }

    public void PlayMusic()
    {
        if (musicSource == null || backgroundMusic == null) return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayClick()
    {
        PlaySfx(clickSound);
    }

    public void PlayTadam()
    {
        PlaySfx(tadamSound);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void MuteAll()
    {
        if (musicSource != null) musicSource.volume = 0f;
        if (sfxSource != null) sfxSource.volume = 0f;
    }

    public void UnmuteAll()
    {
        if (musicSource != null) musicSource.volume = musicVolume;
        if (sfxSource != null) sfxSource.volume = sfxVolume;
    }
}
