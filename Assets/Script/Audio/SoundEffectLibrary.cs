using System;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectLibrary : MonoBehaviour
{
    [SerializeField] private SoundFXGroup[] SoundFXGroups;
    //string = name
    private Dictionary<string, List<AudioClip>> soundDictionary;

    private void Awake()
    {
        InitializeDictionary();
    }

    private void InitializeDictionary()
    {
        soundDictionary = new Dictionary<string, List<AudioClip>>();
        foreach (SoundFXGroup sfg in SoundFXGroups)
        {
            soundDictionary[sfg.name] = sfg.audioClips;
        }
    }

    //permette di avere SoundFX diversi per lo stesso oggetto
    public AudioClip GetRandomClip(string name)
    {
        if (soundDictionary.ContainsKey(name))
        {
            List<AudioClip> audioClips = soundDictionary[name];
            if (audioClips.Count > 0)
            {
                return audioClips[UnityEngine.Random.Range(0, audioClips.Count)];
            }
        }

        return null;
    }

    [System.Serializable] //permette di essere visto dall'Ispector
    public struct SoundFXGroup
    {
        public string name;
        public List<AudioClip> audioClips;
    }
}
