using UnityEngine;

public class LightingController : MonoBehaviour
{
    public static LightingController Instance;
    private Animator animator;
    [SerializeField] private Animator lampAnimator;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
        
        animator = GetComponent<Animator>();
    }
    
    void Start()
    {
        if (GameController.Instance)
            GameController.Instance.GameStarted += OnGameStarted;
    }

    private void OnGameStarted()
    {
        animator.SetTrigger("Start");    
        lampAnimator.SetTrigger("Start");    
    }
}
