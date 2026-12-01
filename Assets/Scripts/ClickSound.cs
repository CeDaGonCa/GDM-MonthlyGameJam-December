using UnityEngine;
using UnityEngine.InputSystem;

public class ClickSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip click;

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && click != null)
        {
            audioSource.PlayOneShot(click);
        }
    }
}
