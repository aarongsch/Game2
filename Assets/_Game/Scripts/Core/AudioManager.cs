using UnityEngine;

// Plays music and sound effects. Use: AudioManager.Instance.PlaySFX(clip)
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // Starts by itself if set
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    AudioSource musicSource;
    AudioSource sfxSource;

    void Awake()
    {
        Instance = this;

        // Two audio sources, made by code so there is nothing to set up
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    void Start()
    {
        if (music != null) PlayMusic(music);
    }

    public void PlaySFX(AudioClip clip)
    {
        // No sound yet? Then do nothing.
        if (clip == null) return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }
}