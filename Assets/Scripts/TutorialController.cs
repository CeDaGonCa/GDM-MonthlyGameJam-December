using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using UnityEngine.InputSystem;
using System.Linq;

public class TutorialController : MonoBehaviour
{
    [Header("-----John Tutorial Side-----")]
    [SerializeField] FreeLookCameraController cameraController;
    [SerializeField] Image JohnTutorial;
    [SerializeField] TMP_Text JohnText;
    [SerializeField] Image JohnTextBubble;

    [Header("-----Player Side-----")]
    [SerializeField] TMP_Text YouText;
    [SerializeField] Image YouTextBubble;
    [Header("-----Dialogue Parameters-----")]
    [SerializeField] float pauseInLineBreak;
    [SerializeField] float lettersPerSecond;
    [SerializeField] float fadeInTime = 1f;
    [SerializeField] float StartWaitTime = 2f;
    [SerializeField] float InBetweenDialogueTime = 2f;
    [Header("-----Dialogue References-----")]
    [SerializeField] Dictionary<JohnTutorialExpressions, Sprite> JohnTutorialSprites;
    [SerializeField] List<JohnTalk> _johnDialogue;
    [TextArea]
    [SerializeField] List<String> _thoughts;
    
    // private
    private bool advancePressed = false;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        JohnTextBubble.gameObject.SetActive(false);
        YouTextBubble.gameObject.SetActive(false);
        SetHighlightObjects(false);
        StartCoroutine(CoroutineStart());
    }

    private void SetHighlightObjects(bool active)
    {
        foreach (var talk in _johnDialogue)
        {
            if (talk.highlightObject == null) continue;
            //Debug.Log($"Setting alpha of {talk.highlightObject.gameObject.name} to zero");
            talk.highlightObject.alpha = active? 1f: 0f;
        }
    }
    IEnumerator CoroutineStart() // COROUTINES FOR THE WIN BABYYYYYY
    {
        var originalPos = JohnTutorial.rectTransform.position;
        JohnTutorial.rectTransform.position = new Vector3(2 * originalPos.x, originalPos.y);
        yield return new WaitForSeconds(StartWaitTime);
        yield return JohnTutorial.rectTransform.DOMoveX(originalPos.x, 1f, true).WaitForCompletion();
        JohnTextBubble.gameObject.SetActive(true);
        foreach (var talk in _johnDialogue)
        {
            if(talk.highlightObject != null) talk.highlightObject.DOFade(1f,fadeInTime);
            JohnTutorial.sprite = JohnTutorialSprites[talk.expression];
            yield return TypeDialog(talk.dialogText,JohnText);
            yield return WaitForAdvance();
        }
        SetHighlightObjects(false);
        yield return JohnTutorial.rectTransform.DOMoveX(3*originalPos.x,1.5f);
        yield return new WaitForSeconds(InBetweenDialogueTime);
        YouTextBubble.gameObject.SetActive(true);
        foreach (var thought in _thoughts)
        {
            yield return TypeDialog(thought,YouText);
            yield return WaitForAdvance();
        }
        TransitionController.TransitionScene("1. DayOne");
    }
    
    void Update()
    {
        // cameraController.HandleUpdate(false);
        // latch the press so a coroutine sees it even if it wasn't resumed this frame
        if (Keyboard.current.enterKey.wasPressedThisFrame)
            advancePressed = true;
    }
    
    public IEnumerator TypeDialog(string line,TMP_Text textRef) // There is definitely a cleaner way of doing this
    {
        textRef.text = "";
        advancePressed = false;
        AudioManager.Instance.StartDialogueLoop();
        
        foreach (var letter in line.ToCharArray())
        {
            textRef.text += letter;
            
            float wait = 1f / lettersPerSecond;
            if (letter == '\n' || letter == '.') wait += pauseInLineBreak;

            // wait frame by frame so a press can interrupt at any time
            for (float t = 0f; t < wait; t += Time.deltaTime)
            {
                if (advancePressed)
                {
                    textRef.text = line;      // autofill the rest
                    advancePressed = false;  // consume the press
                    yield break;
                }
                yield return null;
            }
        }
    }
    
    IEnumerator WaitForAdvance()
    {
        AudioManager.Instance.StopDialogueLoop();
        advancePressed = false;
        yield return new WaitUntil(() => advancePressed);
        advancePressed = false;
    }
}

[System.Serializable]
public class JohnTalk
{
    [TextArea]
    public String dialogText;
    public JohnTutorialExpressions expression;
    public CanvasGroup highlightObject;
}
public enum JohnTutorialExpressions
{
    POINT_NORMAL, POINT_GLANCE, STAND_NORMAL, STAND_GLANCE
}
