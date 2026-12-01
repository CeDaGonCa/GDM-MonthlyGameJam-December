using UnityEngine;
using UnityEngine.InputSystem;

public class WinScreenController : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            this.enabled = false;
            TransitionController.TransitionScene("MainMenu");
        }       
    }
}
