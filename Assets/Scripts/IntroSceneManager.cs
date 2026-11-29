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
    [Header("References")]
    [SerializeField] Image background;
    [SerializeField] Image prevBackground;
    [SerializeField] Image DialogBox;
    [SerializeField] TMP_Text dialogText;
    [SerializeField] TMP_Text nameText;
    [SerializeField] Sprite textBoxNoSpeaker;
    [SerializeField] Sprite textBoxSpeaker;
    [SerializeField] Image _johnTutorialImage;
    bool isTyping = false;
    bool SceneIsSetUp = true;
    int currentLine = 0;
    int currentScene = 0;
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
        StartCoroutine(TypeDialog(Scenes[currentScene].Lines[currentLine]));
    }
    private void SetScene(int idx)
    {
        prevBackground.sprite = background.sprite;
        SetAlpha(prevBackground, 1f);
        background.sprite = Scenes[idx].Background;
        prevBackground.DOFade(0f, idx == 0 ? 0f : fadeTime);
        //var seq = DOTween.Sequence(prevBackground.DOFade(0f,fadeTime));
    }

    void Update()
    {
        if (currentScene >= Scenes.Count) return;
        if (Keyboard.current.enterKey.isPressed && !isTyping && SceneIsSetUp)
        {
            currentLine++;
            if (currentLine < Scenes[currentScene].Lines.Count)
            {
                CheckDialog();
                StartCoroutine(TypeDialog(Scenes[currentScene].Lines[currentLine]));
            }
            else
            {
                currentLine = 0;
                currentScene++;
                if (currentScene >= Scenes.Count)
                {
                    StartTutorial();
                }
                else
                {
                    StartCoroutine(SetSceneCoroutine(currentScene));
                }
                //StartCoroutine(TypeDialog(Scenes[currentScene].Lines[currentLine])); // This could cause a bug later on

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
                var originalPos = _johnTutorialImage.rectTransform.localPosition;
                _johnTutorialImage.rectTransform.localPosition = new Vector3(2*originalPos.x,originalPos.y,originalPos.z);
                _johnTutorialImage.gameObject.SetActive(true);
                yield return _johnTutorialImage.transform.DOMoveX(originalPos.x, _johnTutorialFadeInTime, true).WaitForCompletion();
            }
            nameText.text = scene.DialogOrder[currentLine];
        }
        else
        {
            DialogBox.sprite = textBoxNoSpeaker;
            nameText.text = "";
        }
    }
    void StartTutorial()
    {
        Debug.Log("Start Scene 5");
        Destroy(gameObject); // Not sure how to do this, probably with scene management
    }
    public IEnumerator TypeDialog(string line)
    {
        isTyping = true;
        dialogText.text = "";
        foreach (var letter in line.ToCharArray())
        {
            dialogText.text += letter;
            if (letter == '\n') yield return new WaitForSeconds(pauseInLineBreak);
            yield return new WaitForSeconds(1f / lettersPerSecond);
        }
        isTyping = false;
    }
}
