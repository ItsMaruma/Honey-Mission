using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    private float musicVolume = 0.1f;
    private float sfxVolume = 1f;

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

    private void Start()
    {
        musicVolume = musicSource.volume;
        sfxVolume = sfxSource.volume;

        PlayMusic();
    }

    [Header("SFX")]
    public AudioClip clickSound;
    public AudioClip tadamSound;

    [Header("Music")]
    public AudioClip backgroundMusic;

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
        musicSource.volume = 0f;
        sfxSource.volume = 0f;
    }

    public void UnmuteAll()
    {
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }
}