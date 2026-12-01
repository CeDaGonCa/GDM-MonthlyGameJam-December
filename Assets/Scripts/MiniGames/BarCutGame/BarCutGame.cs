
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BarCutGame : MinigameTypeController
{
    [Header("Parameters")]
    [SerializeField] float _pointerSpeed = 2f;
    [SerializeField] float _objectiveSpeed = 0f;
    [SerializeField] float _tolerance = 1f;
    [SerializeField] int _numOfHits = 3;
    [SerializeField] Color[] textColors = { Color.red, Color.yellow, Color.green };

    [Header("References")]
    [SerializeField] GameObject Bar;
    [SerializeField] GameObject Pointer;
    [SerializeField] GameObject Objective;
    [SerializeField] private float barDimensions;
    [SerializeField] private TextMeshProUGUI ProgressText;

    [Header("Audio")]
    public AudioClip SuccesfullHitSound;
    public AudioClip FailedHitSound;

    private int currentHits = 0;
    private bool isMoving = false;

    private int _pointerDirection = 1;
    private int _objectiveDirection = 1;

    public override void StartGame()
    {
        base.StartGame();
        RandomizeObjective();
        currentHits = 0;
        ProgressText.text = $"{currentHits}/{_numOfHits} hits";
        UpdateColor();
        isMoving = true;
    }
    private void RandomizeObjective()
    {
        Vector3 tmp = Objective.transform.localPosition;
        tmp.y = UnityEngine.Random.Range(-1 * barDimensions, barDimensions);
        Objective.transform.localPosition = tmp;
    }

    protected override void Update()
    {
        base.Update();

        if (!isMoving) return;

        MoveObject(Pointer, _pointerSpeed, ref _pointerDirection);
        if(_pointerSpeed > 0.0) MoveObject(Objective, _objectiveSpeed, ref _objectiveDirection);

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if ((Pointer.transform.localPosition - Objective.transform.localPosition).magnitude <= _tolerance)
            {
                Hit();
            }
            else
            {
                AudioManager.Instance.PlaySound(FailedHitSound);
                LoseTime(0.2f);
            }
        }
    }
    void MoveObject(GameObject obj, float speed, ref int direction)
    {
        obj.transform.localPosition += direction * speed * Time.deltaTime * Vector3.up;
        if (obj.transform.localPosition.y > barDimensions)
        {
            direction = -1;
        }
        else if (obj.transform.localPosition.y < -1 * barDimensions)
        {
            direction = 1;
        }
    }
    void UpdateColor()
    {
        float progress = 1.0f * currentHits / _numOfHits;
        ProgressText.color = textColors[Math.Clamp(Mathf.FloorToInt(progress * textColors.Length), 0, textColors.Length)];
    }

    void Hit()
    {
        AudioManager.Instance.PlaySound(SuccesfullHitSound);
        currentHits++;
        ProgressText.text = $"{currentHits}/{_numOfHits} hits";
        RandomizeObjective();
        if (currentHits >= _numOfHits)
        {
            GameWon();
        }
        else
        {
            UpdateColor();
        }
    }

    void GameWon()
    {
        isMoving = false;
        Debug.Log("You won");
        FinishMiniGame();
    }
}
