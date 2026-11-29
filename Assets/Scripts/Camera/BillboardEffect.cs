using UnityEngine;

public class BillboardEffect : MonoBehaviour
{
    [Range(0f, 1f)]
    [Tooltip("0 = never rotates, 1 = fully faces the camera (normal billboard)")]
    public float followStrength = 0.2f;

    [Tooltip("Max degrees the sprite can turn away from its placed rotation. 0 = no limit")]
    public float maxAngle = 0f;

    [Tooltip("Higher = snappier, 0 = instant")]
    public float smoothing = 0f;

    [Tooltip("Set to 180 if your quad faces -Z and shows up backwards")]
    public float yawOffset = 0f;

    Camera cam;
    float baseYaw;      // the rotation the sprite was placed with
    float currentYaw;

    void Start()
    {
        cam = Camera.main;
        baseYaw = transform.eulerAngles.y;
        currentYaw = baseYaw;
    }

    void LateUpdate()
    {
        float camYaw = cam.transform.eulerAngles.y + yawOffset;
        float target = Mathf.LerpAngle(baseYaw, camYaw, followStrength);

        if (maxAngle > 0f)
        {
            float delta = Mathf.DeltaAngle(baseYaw, target);
            target = baseYaw + Mathf.Clamp(delta, -maxAngle, maxAngle);
        }

        currentYaw = smoothing > 0f
            ? Mathf.LerpAngle(currentYaw, target, 1f - Mathf.Exp(-smoothing * Time.deltaTime))
            : target;

        transform.rotation = Quaternion.Euler(0f, currentYaw, 0f);
    }
}