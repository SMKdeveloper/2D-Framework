using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    
    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgMusicSource;
    [SerializeField] private AudioSource sfxSource;
    
    public SoundData[] sounds;
    public static AudioManager AudioInstance;
    
    void Awake() {
        if (AudioInstance == null) 
        {
            AudioInstance = this;
        } 
        else 
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        
        foreach (SoundData s in sounds) 
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.loop = s.loop;
        }
    }

    public void Play(string songName) 
    {
        SoundData s = Array.Find(sounds, sound => sound.name == songName);
        if (s == null) 
        {
            Debug.LogWarning("Sound: " + songName + " not found!");
            return;
        }
        s.source.Play();
    }

    public void Stop(string songName)
    {
        SoundData s = Array.Find(sounds, sound => sound.name == songName);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + songName + " not found!");
            return;
        }
        s.source.Stop();
    }
    
    public void MuteSound()
    {
        foreach (SoundData s in sounds) 
        {
            s.source.mute = !s.source.mute;
        }
    }
}