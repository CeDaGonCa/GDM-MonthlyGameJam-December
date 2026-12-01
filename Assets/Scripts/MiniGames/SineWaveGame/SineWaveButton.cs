using UnityEngine;

public class SineWaveButton : MonoBehaviour, Interactable
{
    [SerializeField] SineWave sineWave;
    [SerializeField] bool Adds;
    [SerializeField] bool changesFreq;
    
    [Header("Audio")]
    public AudioClip SineButtonUp;
    public AudioClip SineButtonDown;
    
    public void Interact()
    {
        Debug.Log("Interacted on raycast THIS SHOULDN'T HAPPEN");
        sineWave.ChangeValues(Adds,changesFreq);
    }

    void OnMouseDown()
    {
        AudioManager.Instance.PlaySound(Adds ? SineButtonUp : SineButtonDown);
        //Debug.Log("Interacted on mouse down");
        sineWave.ChangeValues(Adds, changesFreq);
    }
}
