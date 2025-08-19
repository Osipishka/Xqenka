using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bounceSound;
    [SerializeField] private AudioClip ballDestroySound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip purchaseSound;
    [SerializeField] private AudioClip equipSound;
    [SerializeField] private AudioClip backgroundMusic;

    private bool soundsEnabled = true;
    private bool musicEnabled = true;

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
        LoadSoundSettings();
        StartMusic();
    }

    public void StartAllSounds()
    {
        soundsEnabled = true;
        SaveSoundSettings();
    }

    public void StopAllSounds()
    {
        soundsEnabled = false;
        SaveSoundSettings();
    }

    public void StartMusic()
    {
        musicEnabled = true;
        SaveSoundSettings();
        if (!musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicEnabled = false;
        SaveSoundSettings();
        musicSource.Stop();
    }

    private void SaveSoundSettings()
    {
        PlayerPrefs.SetInt("SoundsEnabled", soundsEnabled ? 1 : 0);
        PlayerPrefs.SetInt("MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadSoundSettings()
    {
        soundsEnabled = PlayerPrefs.GetInt("SoundsEnabled", 1) == 1;
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;

        if (!musicEnabled)
        {
            musicSource.Stop();
        }
    }

    public bool AreSoundsEnabled()
    {
        return soundsEnabled;
    }

    public bool IsMusicEnabled()
    {
        return musicEnabled;
    }

    private void PlaySound(AudioClip clip)
    {
        if (soundsEnabled && clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }
    }

    public void PlayBounceSound()
    {
        PlaySound(bounceSound);
    }

    public void PlayBallDestroySound()
    {
        PlaySound(ballDestroySound);
    }

    public void PlayButtonClickSound()
    {
        PlaySound(buttonClickSound);
    }

    public void PlayPurchaseSound()
    {
        PlaySound(purchaseSound);
    }

    public void PlayEquipSound()
    {
        PlaySound(equipSound);
    }
}