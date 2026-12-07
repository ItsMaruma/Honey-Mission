using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    private const string MutePrefKey = "AudioMuted";

    public static SoundManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public bool IsMuted { get; private set; }

    private float musicVolume = 0.1f;
    private float sfxVolume = 1f;

    [Header("SFX")]
    public AudioClip clickSound;
    public AudioClip shootSound;
    public AudioClip rockBreakSound;
    public AudioClip impactSound;
    public AudioClip webHitSound;
    public AudioClip winSound;

    [Header("Music")]
    public AudioClip backgroundMusic;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            IsMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
            SceneManager.sceneLoaded += OnSceneLoaded;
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
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void Start()
    {
        if (musicSource != null) musicVolume = musicSource.volume;
        if (sfxSource != null) sfxVolume = sfxSource.volume;

        ApplyMuteState();
        PlayMusic();
        UpdateMuteButtonLabel();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu")
        {
            UpdateMuteButtonLabel();
        }
    }

    private void UpdateMuteButtonLabel()
    {
        TMP_Text muteLabel = GameObject.Find("Canvas/Button")?.GetComponentInChildren<TMP_Text>();
        if (muteLabel != null) muteLabel.text = IsMuted ? "Unmute" : "Mute";
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        AudioListener.pause = !hasFocus;
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        AudioListener.pause = pauseStatus;
    }

    public void PlayMusic()
    {
        if (musicSource == null || backgroundMusic == null) return;

        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayClick() => PlaySfx(clickSound, 0.9f, 0.03f);
    public void PlayShoot() => PlaySfx(shootSound, 0.85f, 0.07f);
    public void PlayRockBreak() => PlaySfx(rockBreakSound, 0.95f, 0.08f);
    public void PlayImpact() => PlaySfx(impactSound, 0.70f, 0.08f);
    public void PlayWebHit() => PlaySfx(webHitSound, 0.85f, 0.06f);
    public void PlayWin() => PlaySfx(winSound, 0.95f, 0f);

    private void PlaySfx(AudioClip clip, float volumeScale = 1f, float pitchJitter = 0f)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.pitch = pitchJitter > 0f ? 1f + Random.Range(-pitchJitter, pitchJitter) : 1f;
        sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void MuteAll()
    {
        IsMuted = true;
        PlayerPrefs.SetInt(MutePrefKey, 1);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    public void UnmuteAll()
    {
        IsMuted = false;
        PlayerPrefs.SetInt(MutePrefKey, 0);
        PlayerPrefs.Save();
        ApplyMuteState();
    }

    private void ApplyMuteState()
    {
        if (musicSource != null) musicSource.volume = IsMuted ? 0f : musicVolume;
        if (sfxSource != null) sfxSource.volume = IsMuted ? 0f : sfxVolume;
    }

    public void ToggleMute()
    {
        if (IsMuted)
        {
            UnmuteAll();
        }
        else
        {
            MuteAll();
        }

        GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        TMP_Text label = selected != null ? selected.GetComponentInChildren<TMP_Text>() : null;
        if (label != null)
        {
            label.text = IsMuted ? "Unmute" : "Mute";
        }
    }
}
