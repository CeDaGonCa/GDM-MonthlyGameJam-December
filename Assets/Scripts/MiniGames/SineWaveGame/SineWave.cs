using System;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(LineRenderer))]
public class SineWave : MonoBehaviour
{
    [SerializeField] int points = 50;
    [SerializeField] float amplitude = 1;
    [SerializeField] float frequency = 1;
    [SerializeField] float frequencyLimit = 2f;
    [SerializeField] float amplitudeLimit = 1f;
    [SerializeField] float lineWidth = 0.05f;

    [SerializeField] float margins = 2f;
    public float ChangeAmount { get; set; } = 0f;
    [SerializeField] Transform device;

    public Action OnSineWaveChanged;

    private LineRenderer lineRenderer;
    bool SetUp = false;
    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.alignment = LineAlignment.View;
        lineRenderer.useWorldSpace = false;
        lineRenderer.widthCurve = AnimationCurve.Constant(0f, 1f, lineWidth * transform.lossyScale.y * 4f);
        //SineLimits = new Vector2(0,3);
    }
    bool ChangeAmplitude = false;
    public void SetUpWave(float changeAmt, bool changeAmp)
    {
        ChangeAmount = changeAmt;
        ChangeAmplitude = changeAmp;
        RandomizeWave();
        SetUp = true;
    }
    public float RandomizeWave()
    {
        frequency = Random.Range(1, (int)(frequencyLimit / ChangeAmount)) * ChangeAmount;
        if (ChangeAmplitude)
        {
            amplitude = Random.Range(1, (int)(amplitudeLimit / ChangeAmount)) * ChangeAmount;
            Debug.Log($"Amplitude is {amplitude}");
        }
        return frequency;
    }


    void Update()
    {
        if (!SetUp) return;
        Vector3 scale = new Vector3(transform.localScale.x * device.localScale.x, transform.localScale.y * device.localScale.y,
                transform.localScale.z);
        //scale = transform.lossyScale;
        Vector3 offset = new Vector3(0, transform.position.y, transform.position.z - (scale.z / 2));
        //Vector3 offset = transform.position - new Vector3(scale.x/2,0,scale.z/2);

        float xStart = transform.position.x - scale.x / 2;
        float xFinish = transform.position.x + scale.x / 2;
        //float xStart = transform.position.x - scale.x / 2 + margins;
        //float xFinish = transform.position.x + scale.x / 2 - margins;
        float TAU = 2 * Mathf.PI;

        lineRenderer.positionCount = points;
        for (int currentPoint = 0; currentPoint < points; currentPoint++)
        {
            float progress = (float)currentPoint / (points - 1);

            //lineRenderer.SetPosition(currentPoint, transform.TransformPoint(local));
            float x = Mathf.Lerp(xStart, xFinish, progress);
            x = progress - 0.5f;
            float y = amplitude * Mathf.Sin((TAU * frequency * x) + Time.timeSinceLevelLoad);
            y = Mathf.Sin(progress * frequency * TAU + Time.timeSinceLevelLoad) * amplitude;
            lineRenderer.SetPosition(currentPoint, new Vector3(x, y, 0));
            //lineRenderer.SetPosition(currentPoint, transform.TransformPoint(new Vector3(x, y, 0.01f)));
        }
    }
    bool gameWon = false;
    public void GameWon() => gameWon = true;
    public void ChangeValues(bool Adds, bool changeFreq)
    {
        if (gameWon) return;
        if (changeFreq)
        {
            frequency = Mathf.Clamp(frequency + (Adds ? 1 : -1) * ChangeAmount, ChangeAmount, frequencyLimit);
        }
        else if (ChangeAmplitude)
        {
            amplitude = Mathf.Clamp(amplitude + (Adds ? 1 : -1) * ChangeAmount, ChangeAmount, amplitudeLimit);
        }

        OnSineWaveChanged?.Invoke();
    }
    public float Frequency => frequency;
    public float Amplitude => amplitude;
}