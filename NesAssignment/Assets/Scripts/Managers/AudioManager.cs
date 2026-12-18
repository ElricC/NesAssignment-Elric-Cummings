using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    #region Tunable Parameters
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Background Music (MP3 and OGG)")]
    public AudioClip titleMusic;
    public AudioClip gameplayMusic;
    public AudioClip gameOverCreditsMusic;

    [Header("Sound Effects (MP3)")]
    public AudioClip whipSFX;
    [Range(0f, 1f)] public float whipVolume = 1f;

    public AudioClip enemyHitSFX;
    [Range(0f, 1f)] public float enemyHitVolume = 1f;

    public AudioClip pickupSFX;
    [Range(0f, 1f)] public float pickupVolume = 1f;

    public AudioClip playerHurtSFX;
    [Range(0f, 1f)] public float playerHurtVolume = 1f;

    public AudioClip buttonClickSFX;
    [Range(0f, 1f)] public float buttonClickVolume = 1f;
    #endregion

    void Awake()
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

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip, float customVolume = 1f)
    {
        if (sfxSource == null || clip == null) return;

        float clipVolume = 1f;
        if (clip == whipSFX) clipVolume = whipVolume;
        else if (clip == enemyHitSFX) clipVolume = enemyHitVolume;
        else if (clip == pickupSFX) clipVolume = pickupVolume;
        else if (clip == playerHurtSFX) clipVolume = playerHurtVolume;
        else if (clip == buttonClickSFX) clipVolume = buttonClickVolume;

        sfxSource.PlayOneShot(clip, customVolume * clipVolume);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSFX);
    }
}
