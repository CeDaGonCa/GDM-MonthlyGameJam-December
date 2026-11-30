using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class FailScreen : MonoBehaviour
{
    [SerializeField] float fadeInTime = 0.5f;
    [SerializeField] GameObject _buttons;
    private CanvasGroup canvasGroup;
    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }
    void Start()
    {
        _buttons.SetActive(false);
    }
    public void OnFail() => canvasGroup.DOFade(1f,fadeInTime).OnComplete(() => _buttons.SetActive(true));
    public void Retry() => TransitionController.TransitionScene(SceneManager.GetActiveScene().name);
    public void GoToMenu () => TransitionController.TransitionScene(SceneManager.GetActiveScene().name);
    public void Quit() => Application.Quit();
}
