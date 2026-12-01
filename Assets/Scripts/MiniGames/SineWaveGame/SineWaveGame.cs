using System;
using UnityEngine;

public class SineWaveGame : MinigameTypeController
{
    [SerializeField] float tolerance = 0.02f;
    [SerializeField] float completionTime = 5f;
    [SerializeField] float changeAmount = 0.05f;
    [SerializeField] float minDistance = 0.4f;
    [SerializeField] SineWave ReferenceWave;
    [SerializeField] SineWave PlayerWave;
    [SerializeField] bool ChangeAmplitude = false;

    bool GameWon = false;
    
    void Start()
    {
        PlayerWave.OnSineWaveChanged += OnSineWaveChanged;
    }

    void OnSineWaveChanged()
    {
        if (GameWon) return;
        Debug.Log($"References freq: {ReferenceWave.Frequency} \n Player's Freq: {PlayerWave.Frequency}");
        if (Mathf.Abs(ReferenceWave.Frequency - PlayerWave.Frequency) <= tolerance)
        {
            if (ChangeAmplitude)
            {
                if (Mathf.Abs(ReferenceWave.Amplitude - PlayerWave.Amplitude) <= tolerance) WinGame();
            }
            else
            {
                WinGame();
            }
        }
    }
    private void WinGame()
    {
        GameWon = true;
        PlayerWave.GameWon();
        FinishMiniGame();
    }

    public override void StartGame()
    {
        base.StartGame();

        // Probably something to set the Waves if needed
        GameWon = false;
        Debug.Log("Reset the player wave");
        Debug.Log("Set the reference wave to some random");
        PlayerWave.SetUpWave(changeAmount, ChangeAmplitude);
        ReferenceWave.SetUpWave(changeAmount, ChangeAmplitude);
        float playerFreq = PlayerWave.Frequency;
        float referenceFreq = ReferenceWave.Frequency;
        while (Math.Abs(playerFreq - referenceFreq) <= minDistance)
        {
            playerFreq = PlayerWave.RandomizeWave();
            referenceFreq = ReferenceWave.RandomizeWave();
        }
    }
}