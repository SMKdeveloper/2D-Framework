using UnityEngine;

[RequireComponent(typeof(AudioSource))] // Evita che ti dimentichi di aggiungere l'AudioSource nell'Inspector
public class MusicManager : MonoBehaviour
{

    public static MusicManager Instance { get; private set; }
    
    private AudioSource audioSource;
    public AudioClip backgroundMusic;
    
    [Range(0f, 1f)] // Crea uno slider comodo nell'Inspector di Unity
    public float backgroundVolume = 0.3f;

    //Singleton Logic
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // FONDAMENTALE: mantiene la musica attiva tra le scene
        
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = backgroundVolume;
        audioSource.loop = true; // Ci assicuriamo che la musica vada in loop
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

    public void SetVolume(float volume)
    {
        backgroundVolume = volume;
        audioSource.volume = volume;
    }
}
