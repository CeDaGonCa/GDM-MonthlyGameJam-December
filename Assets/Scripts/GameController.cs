using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using Object = UnityEngine.Object;

public class MiniGameInstance
{
    public bool Completed;
    public TaskWidget Task;
}

// Overarching "GameController/Manager", controls current game state (controller) and player's status
public class GameController : MonoBehaviour
{
    [Header("Controllers")]
    [SerializeField] FreeLookCameraController cameraController;
    [SerializeField] MiniGameController miniGameController;
    
    [Header("Triggers")]
    [SerializeField] Transform miniGameTriggers;
    private Dictionary<MiniGameTrigger, MiniGameInstance> MinigameCompletion = new();
    
    [Header("UI References")] // dont put UI refs in managers usually, but its a gamejam so wtv 
    public CanvasGroup HighlightsHUD;
    public Transform Hands;
    
    // sourced from the UI controller
    private TextMeshProUGUI TimerText;
    private TaskListController taskListController;
    private TextMeshProUGUI OpeningText;
    private CanvasGroup ShownInGameHUD;
    // side tangent but advice - to create maintainable and decoupled systems, the manager should NEVER *know* about the UI,
    // instead, the UI should simply subscribe to Events that the managers/controllers fire, which is why this current setup is bad
    // if it were for bigger projects, but ok for just a gamejam, at worst u can also just have a UI controller that manages the UI, 
    // but ive fully lost the plot in this project
    
    [Header("Design Values")]
    public float TimeForLevel = 180;
    public LevelData levelData;

    // State
    public float TimeRemaining;
    private bool IsGameStarted = false;
    public Action GameStarted;
    
    public static GameController Instance { get; private set; }
    public GameState State { get; private set; }
    
    void Awake()
    {
        if (Instance != null) Debug.Log("There is already a GameController in play");
        Instance = this;
    }
    
    IEnumerator Start()
    {
        // Setup and Initialization =========================================================
        TimerText = UIController.instance.TimerText;
        taskListController = UIController.instance.taskListController;
        ShownInGameHUD = UIController.instance.ShownInGameHUD;
        OpeningText = UIController.instance.OpeningText;
        HighlightsHUD.alpha = 0;

        
        Debug.Log("Why is this happening " + gameObject);
            foreach (MiniGameTrigger Trigger in Object.FindObjectsByType<MiniGameTrigger>())
            {
                Debug.Log(Trigger.gameObject);
                Trigger.OnGameStart += GameStart;
                TaskWidget task = taskListController.CreateTask(Trigger.MinigameData);
                MinigameCompletion.Add(Trigger, new MiniGameInstance(){Completed = false, Task = task});
            }
        
        miniGameController.OnMiniGameSuccessfullyCompleted += OnCompletedMiniGame;
        
        
        // OPENING SEQUENCE =============================================================
        string text = levelData.DayName;
        AudioManager.Instance.StartTypewriterLoop();
        foreach (char c in text)
        {
            OpeningText.text += c;
            yield return new WaitForSeconds(0.2f);
        }
        AudioManager.Instance.StopDialogueLoop();
        yield return new WaitForSeconds(0.2f);
        GameStarted?.Invoke();
        HighlightsHUD.DOFade(1f, 2f);
        yield return new WaitForSeconds(0.3f);
        while (OpeningText.text.Length > 0)
        {
            OpeningText.text = OpeningText.text.Substring(0, OpeningText.text.Length - 1);
            yield return new WaitForSeconds(0.1f);
        }

        ShownInGameHUD.DOFade(1, 2.5f);
        TimeRemaining = levelData.LevelTime;
        IsGameStarted = true;
            
        State = GameState.FREECAMERA;
        cameraController.HandleStart();
        Hands.DOLocalMoveY(0, 0.5f);
        // =================================================================================
    }
    
    void Update()
    {
        if (!IsGameStarted)
            return;
        
        if (State == GameState.MINIGAME)
        {
            miniGameController.HandleUpdate();
        }
        else if (State == GameState.FREECAMERA)
        {
            cameraController.HandleUpdate();
        }
        
        // increment timer/life
        TimeRemaining -= Time.deltaTime;
        TimerText.text = FormatTime(TimeRemaining);

        if (TimeRemaining <= 0)
        {
            IsGameStarted = false;
            UIController.instance.StopUI();
            Hands.DOLocalMoveY(-1, 0.5f);
            TransitionController.TransitionScene("FailScreen");
        }
        
#if UNITY_EDITOR
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            foreach (MiniGameTrigger Trigger in MinigameCompletion.Keys)
            {
                OnCompletedMiniGame(Trigger);
            }
        }
#endif
        
    }

    private void OnCompletedMiniGame(MiniGameTrigger trigger)
    {
        if (trigger == null || !MinigameCompletion.ContainsKey(trigger))
            return;

        MinigameCompletion[trigger].Completed = true;
        MinigameCompletion[trigger].Task.MarkComplete(true);
        
        // check if this was the last one
        foreach (MiniGameInstance miniGameInstance in MinigameCompletion.Values)
        {
            if (!miniGameInstance.Completed)
                return;
        }
        
        // didn't return, meaning all are completed
        StartCoroutine(FinishedAllMinigamesRoutine());
    }

    IEnumerator FinishedAllMinigamesRoutine()
    {
        Debug.Log("Finished all games");
        UIController.instance.StopUI();
        Hands.DOLocalMoveY(-1, 0.5f);
        yield return new WaitForSeconds(0.6f);
        
        TransitionController.TransitionScene(levelData.NextSceneName);
    }
    
    public void ChangeState(GameState newState)
    {
        // prolly would want to do an actual statemachine type of thing
        if (newState == State) 
            return; // returning if the same state

        IEnumerator SwitchState()
        {
            yield return null;

            if (newState == GameState.MINIGAME)
            {
                Cursor.lockState = CursorLockMode.Confined;
                Hands.DOLocalMoveY(-1, 0.5f);
            }
            else if (newState == GameState.FREECAMERA)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Hands.DOLocalMoveY(0, 0.5f);
            }
        
            HighlightsHUD.DOFade(newState == GameState.MINIGAME ? 0 : 1, 0.2f);
            State = newState;
        }
        
        StartCoroutine(SwitchState());
    }

    // ignore this, this UI code should NOT be in manager, have more layers usually but for this idrc
    public void LoseTime(float duration = 1f, int flashes = 3)
    {
        TimeRemaining -= 10f;
        TimerText.DOKill();                 // stop any flash already running
        TimerText.color = Color.white;
        
        float half = duration / (flashes * 2f);

        Sequence seq = DOTween.Sequence().SetTarget(TimerText);
        for (int i = 0; i < flashes; i++)
        {
            seq.Append(TimerText.DOColor(Color.red, half));
            seq.Append(TimerText.DOColor(Color.white, half));
        }
    }
    
    private void GameStart(MiniGameTrigger trigger)
    {
        ChangeState(GameState.MINIGAME);
        miniGameController.StartGame(trigger);
    }

    string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int minutes = total / 60;
        int secs = total % 60;
        return $"{minutes:00}:{secs:00}";
    }
}

public enum GameState
{
    MINIGAME, FREECAMERA
}