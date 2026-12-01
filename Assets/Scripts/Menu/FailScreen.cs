using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class FailScreen : MonoBehaviour
{
    [SerializeField] float fadeInTime = 0.5f;
    [SerializeField] GameObject _buttons;
    private CanvasGroup canvasGroup;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Confined;
    }
    
    public void OnFail() => canvasGroup.DOFade(1f,fadeInTime).OnComplete(() => _buttons.SetActive(true));
    public void Retry() => TransitionController.TransitionScene("1. DayOne");
    public void GoToMenu () => TransitionController.TransitionScene(SceneManager.GetActiveScene().name);
    public void Quit() => Application.Quit();
}
