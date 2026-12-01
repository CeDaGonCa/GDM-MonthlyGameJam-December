
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BarCutGame : MinigameTypeController
{
    [Header("Parameters")]
    [SerializeField] float pointerSpeed = 2f;
    [SerializeField] float tolerance = 1f;
    [SerializeField] int _numOfHits = 3;
    [SerializeField] Color[] textColors = { Color.red, Color.yellow, Color.green };

    [Header("References")]
    [SerializeField] GameObject Bar;
    [SerializeField] GameObject Pointer;
    [SerializeField] GameObject Objective;
    [SerializeField] private float barDimensions;
    [SerializeField] private TextMeshProUGUI ProgressText;
    
    private int currentHits = 0;
    private bool isMoving = false;
    
    private int direction = 1;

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
        
        Pointer.transform.localPosition += direction * pointerSpeed * Time.deltaTime * Vector3.up;
        if (Pointer.transform.localPosition.y > barDimensions)
        {
            direction = -1;
        }
        if (Pointer.transform.localPosition.y < -1 * barDimensions)
        {
            direction = 1;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if ((Pointer.transform.localPosition - Objective.transform.localPosition).magnitude <= tolerance)
            {
                Hit();
            }
            else
            {
                LoseTime(0.2f);
            }
        }
    }
    void UpdateColor()
    {
        float progress = 1.0f * currentHits / _numOfHits;
        ProgressText.color = textColors[Math.Clamp(Mathf.FloorToInt(progress * textColors.Length), 0, textColors.Length)];
    }
    
    void Hit()
    {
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
