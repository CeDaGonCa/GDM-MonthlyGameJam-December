using System.Collections;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.VectorGraphics;

public class IntroSceneManager : MonoBehaviour
{
    [Header("Parameters")]
    [SerializeField] float lettersPerSecond;
    [SerializeField] float pauseInLineBreak = 0.5f;
    [SerializeField] float fadeTime = 0.5f;
    [SerializeField] List<ScenePart> Scenes;
    [SerializeField] float _johnTutorialFadeInTime = 3f;
    public string NextScene = "1. DayOnePre";
    
    [Header("References")]
    [SerializeField] Image background;
    [SerializeField] Image prevBackground;
    [SerializeField] Image DialogBox;
    [SerializeField] TMP_Text dialogText;
    [SerializeField] TMP_Text nameText;
    [SerializeField] Sprite textBoxNoSpeaker;
    [SerializeField] Sprite textBoxSpeaker;
    [SerializeField] Image _johnTutorialImage;
    [SerializeField] private Dictionary<string, Sprite> JohnPoses;
    
    bool isTyping = false;
    bool SceneIsSetUp = true;
    int currentLine = 0;
    int currentScene = 0;

    private string currentLineText;
    private Coroutine currentTypingCoroutine;
    
    void Start()
    {
        dialogText.text = "";
        nameText.text = "";
        prevBackground.sprite = background.sprite;
        DialogBox.sprite = textBoxNoSpeaker;
        _johnTutorialImage.gameObject.SetActive(false);
        SetAlpha(prevBackground, 0f);
        StartScene();
    }
    private void SetAlpha(Image image, float value)
    {
        var TmpColor = image.color;
        TmpColor.a = value;
        image.color = TmpColor;
    }
    public void StartScene()
    {
        if (Scenes.Count == 0)
        {
            Debug.Log("No references on Scenes");
            return;
        }
        StartCoroutine(SetSceneCoroutine(0));
    }
    IEnumerator SetSceneCoroutine(int idx)
    {
        SceneIsSetUp = false;
        dialogText.text = "";
        prevBackground.sprite = background.sprite;
        SetAlpha(prevBackground, 1f);
        background.sprite = Scenes[idx].Background;
        yield return prevBackground.DOFade(0f, idx == 0 ? 0f : fadeTime).WaitForCompletion();
        yield return CheckDialogCoroutine();
        SceneIsSetUp = true;
        currentTypingCoroutine = StartCoroutine(TypeDialog(Scenes[currentScene].Lines[currentLine]));
    }
    private void SetScene(int idx)
    {
        prevBackground.sprite = background.sprite;
        SetAlpha(prevBackground, 1f);
        background.sprite = Scenes[idx].Background;
        prevBackground.DOFade(0f, idx == 0 ? 0f : fadeTime);
    }

    void Update()
    {
        if (currentScene >= Scenes.Count) return;

        if (Keyboard.current.enterKey.wasPressedThisFrame && SceneIsSetUp)
        {
            // still typing: autofill the line
            if (isTyping)
            {
                SkipDialogue();
                return;
            }

            // skip to the next line
            currentLine++;
            if (currentLine < Scenes[currentScene].Lines.Count)
            {
                CheckDialog();
                currentTypingCoroutine = StartCoroutine(TypeDialog(Scenes[currentScene].Lines[currentLine]));
            }
            else
            {
                currentLine = 0;
                currentScene++;
                if (currentScene >= Scenes.Count)
                    StartTutorial();
                else
                    StartCoroutine(SetSceneCoroutine(currentScene));
            }
        }
    }

    void CheckDialog()
    {
        var scene = Scenes[currentScene];
        if (scene.IsDialog)
        {
            DialogBox.sprite = textBoxSpeaker;
            nameText.text = scene.DialogOrder[currentLine];
            if (scene.SpritePoseOrder.Count != 0 && scene.SpritePoseOrder[currentLine] != "")
            {
                _johnTutorialImage.sprite = JohnPoses[scene.SpritePoseOrder[currentLine]];
            }
        }
        else
        {
            DialogBox.sprite = textBoxNoSpeaker;
            nameText.text = "";
        }
    }
    IEnumerator CheckDialogCoroutine()
    {
        var scene = Scenes[currentScene];
        if (scene.IsDialog)
        {
            DialogBox.sprite = textBoxSpeaker;
            if (!_johnTutorialImage.gameObject.activeSelf)
            {
                var originalPos = _johnTutorialImage.rectTransform.anchoredPosition;
                if (_johnTutorialImage.GetComponent<CanvasGroup>()) _johnTutorialImage.GetComponent<CanvasGroup>().DOFade(1f, _johnTutorialFadeInTime);
                _johnTutorialImage.rectTransform.anchoredPosition = new Vector2(1500, originalPos.y);
                _johnTutorialImage.gameObject.SetActive(true);
                yield return _johnTutorialImage.rectTransform.DOAnchorPosX(0, _johnTutorialFadeInTime, true).WaitForCompletion();
            }
            nameText.text = scene.DialogOrder[currentLine];
        }
        else
        {
            if (_johnTutorialImage.GetComponent<CanvasGroup>()) _johnTutorialImage.GetComponent<CanvasGroup>().DOFade(0f, 0.4f);
            DialogBox.sprite = textBoxNoSpeaker;
            nameText.text = "";
        }
    }

    void StartTutorial()
    {
        TransitionController.TransitionScene(NextScene);
    }
    
    public IEnumerator TypeDialog(string line)
    {
        isTyping = true;
        currentLineText = line;
        dialogText.text = "";
        AudioManager.Instance.StartDialogueLoop();
        
        foreach (var letter in line.ToCharArray())
        {
            if (letter == '\n' || letter == '.') yield return new WaitForSeconds(pauseInLineBreak);
            dialogText.text += letter;
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        isTyping = false;
        currentTypingCoroutine = null;
        AudioManager.Instance.StopDialogueLoop();
    }

    private void SkipDialogue()
    {
        if (currentTypingCoroutine != null) 
            StopCoroutine(currentTypingCoroutine);
        
        currentTypingCoroutine = null;
        isTyping = false;
        dialogText.text = currentLineText;
        AudioManager.Instance.StopDialogueLoop();
    }
}
