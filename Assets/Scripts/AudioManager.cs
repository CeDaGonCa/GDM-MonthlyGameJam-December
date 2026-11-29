using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public AudioSource EffectsSource;
    public AudioSource MusicSource;

    // random pitch range
    //public float LowPitchRange = .95f;
    //public float HighPitchRange = 1.05f;

    // singleton instance
    public static AudioManager instance = null;

    //init singleton
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        // ensure only one instance
        else if (instance != this)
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
        EffectsSource.Play();
    }

    // music
    public void PlayMusic(AudioClip clip)
    {
        MusicSource.clip = clip;
        MusicSource.Play();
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
