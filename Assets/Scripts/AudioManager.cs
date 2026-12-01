using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class AudioManager : MonoBehaviour
{
    public AudioSource EffectsSource;
    public AudioSource MusicSource;
    
    // im tired boss
    public AudioClip DialogueAudio;
    public AudioClip TypewriterAudio;

    // random pitch range
    //public float LowPitchRange = .95f;
    //public float HighPitchRange = 1.05f;

    // singleton instance
    public static AudioManager Instance = null;

    //init singleton
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        // ensure only one instance
        else if (Instance != this)
        {
            Destroy(gameObject);
        }

        // dont destroy when loading scene
        DontDestroyOnLoad(gameObject);
    }
    
    // sound effect 
    public void PlaySound(AudioClip clip)
    {
        EffectsSource.clip = clip;
        EffectsSource.loop = false;
        EffectsSource.Play();
    }

    // music
    public void PlayMusic(AudioClip clip)
    {
        MusicSource.clip = clip;
        MusicSource.Play();
    }
    
    // im tired boss
    public void StartDialogueLoop()
    {
        if (EffectsSource.isPlaying && EffectsSource.clip == DialogueAudio) return; // already looping
        EffectsSource.clip = DialogueAudio;
        EffectsSource.loop = true;
        EffectsSource.Play();
    }

    // im tired boss
    public void StartTypewriterLoop()
    {
        if (EffectsSource.isPlaying && EffectsSource.clip == TypewriterAudio) return; // already looping
        EffectsSource.clip = TypewriterAudio;
        EffectsSource.loop = true;
        EffectsSource.Play();
    }

    public void StopDialogueLoop()
    {
        EffectsSource.Stop();
    }

    // random clip and random pitch (pitch prob not necessary)
    public void RandomSound(params AudioClip[] clips)
    {
        int randomIndex = Random.Range(0, clips.Length);
       // float randomPitch = Random.Range(LowPitchRange, HighPitchRange);

       // EffectsSource.pitch = randomPitch;
        EffectsSource.clip = clips[randomIndex];
        EffectsSource.Play();
    }
}
