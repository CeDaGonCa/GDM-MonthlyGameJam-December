using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer myMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider SFXSlider;
    [SerializeField] private Slider MasterSlider;

    private void Start()
    {
        //if (PlayerPrefs.HasKey("musicVolume"))
        //{
        //    LoadVolume();
        //}
        //else
        //{
        //    SetMusicVolume();
        //    SetSFXVolume();
        //}

        // init to half slider
        musicSlider.value = 0.5f;
        SFXSlider.value = 0.5f;
        MasterSlider.value = 0.5f;

        SetMasterVolume();
        SetMusicVolume();
        SetSFXVolume();

    }

    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        myMixer.SetFloat("music", Mathf.Log10(volume) * 20);   // sound is logarithmic
       // PlayerPrefs.SetFloat("musicVolume", volume);     // save sound setting even when reopening the game
    }

    public void SetSFXVolume()
    {
        float volume = SFXSlider.value;
        myMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);   // sound is logarithmic
        //PlayerPrefs.SetFloat("SFXVolume", volume);     // save sound setting even when reopening the game
    }

    public void SetMasterVolume()
    {
        float volume = MasterSlider.value;
        myMixer.SetFloat("Master", Mathf.Log10(volume) * 20);   // sound is logarithmic
        //PlayerPrefs.SetFloat("MasterVolume", volume);     // save sound setting even when reopening the game
    }

    //public void LoadVolume()
    //{
    //    musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
    //    SFXSlider.value = PlayerPrefs.GetFloat("SFXVolume");
    //    MasterSlider.value = PlayerPrefs.GetFloat("MasterVolume");
    //    SetMasterVolume();
    //    SetMusicVolume();
    //    SetSFXVolume();
    //}
}
