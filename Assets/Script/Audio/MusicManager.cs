using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    private static MusicManager Instance;
    private AudioSource audioSource;
    public AudioClip backgroundMusic;
    public float backgroundVolume = 0.3f; //Deve essere compreso tra 0 e 1

    //Singleton Logic
    private void Awake()
    {
        //ci assicuriamo che ci sia sempre un manager e che non venga distrutto al cambio scena
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = backgroundVolume;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //game starts
        if (backgroundMusic != null)
        {
            PlayBackgroundMusic(false, backgroundMusic);
        }
    }

    public void PlayBackgroundMusic(bool resetSong, AudioClip audioClip = null) // =null makes the parameter optional
    {
        if (audioClip != null)
        {
            audioSource.clip = audioClip;
        }
        if (audioSource.clip != null)
        {
            if (resetSong)
            {
                audioSource.Stop();
            }

            audioSource.Play();
        }
    }

    public void PauseBackgroundMusic()
    {
        audioSource.Pause();
    }

    public static void SetVolume(float volume)
    {
        Instance.audioSource.volume = volume;
    }
}
