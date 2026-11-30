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
            yield return new WaitUntil( () => Keyboard.current.enterKey.isPressed);
        }
        SetHighlightObjects(false);
        yield return JohnTutorial.rectTransform.DOMoveX(3*originalPos.x,1.5f);
        yield return new WaitForSeconds(InBetweenDialogueTime);
        YouTextBubble.gameObject.SetActive(true);
        foreach (var thought in _thoughts)
        {
            yield return TypeDialog(thought,YouText);
            yield return new WaitUntil( () => Keyboard.current.enterKey.isPressed);
        }
        TransitionController.TransitionScene("1. DayOne");

    }
    void Update()
    {
        cameraController.HandleUpdate(false);
    }
    private void SetAlpha(Image image, float value)
    {
        var TmpColor = image.color;
        TmpColor.a = value;
        image.color = TmpColor;
    }
    public IEnumerator TypeDialog(string line,TMP_Text textRef) // There is definitely a cleaner way of doing this
    {

        textRef.text = "";
        foreach (var letter in line.ToCharArray())
        {
            textRef.text += letter;
            if (letter == '\n' || letter == '.') yield return new WaitForSeconds(pauseInLineBreak);
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }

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
