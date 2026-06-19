using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(SoundEffectLibrary))]
public class SoundEffectManager : MonoBehaviour
{
    public static SoundEffectManager Instance { get; private set; }
    
    private AudioSource audioSource;
    private SoundEffectLibrary soundEffectLibrary;
    
    
    [Range(0f, 1f)] // Crea uno slider comodo nell'Inspector di Unity
    public float sfxVolume = 0.3f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject); // Mantiene gli effetti sonori attivi tra le scene
        
        audioSource = GetComponent<AudioSource>();
        soundEffectLibrary = GetComponent<SoundEffectLibrary>();
    }


    public static void Play(string soundName)
    {
        if (Instance == null) return;
        
        AudioClip audioClip = Instance.soundEffectLibrary.GetRandomClip(soundName);
        if (audioClip != null)
        {
            // PlayOneShot permette la sovrapposizione simultanea di più suoni
            Instance.audioSource.PlayOneShot(audioClip);
        }
    }

    public void SetVolume(float volume)
    {
        sfxVolume = volume;
        audioSource.volume = volume;
    }
}
