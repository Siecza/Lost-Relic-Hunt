using UnityEngine;

public class SimpleCameraLook : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    public PlayerController player;

    [Header("Look Settings")]
    public float horizontalSensitivity = 80f;
    public float verticalSensitivity = 60f;
    public float maxYaw = 30f;
    public float maxPitchUp = 25f;
    public float maxPitchDown = 15f;

    [Header("Smoothing")]
    public float rotateSmoothing = 10f;
    public float recenterSpeed = 3f;

    private Vector3 defaultLocalEuler;
    private float yawOffset = 0f;
    private float pitchOffset = 0f;

    void Start()
    {
        defaultLocalEuler = transform.localEulerAngles;
    }

    void LateUpdate()
    {
        if (target == null) return;

        float dt = Time.deltaTime;

        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        if (Mathf.Abs(mouseX) > 0.001f || Mathf.Abs(mouseY) > 0.001f)
        {
            yawOffset   += mouseX * horizontalSensitivity * dt;
            pitchOffset -= mouseY * verticalSensitivity * dt;

            yawOffset   = Mathf.Clamp(yawOffset,   -maxYaw,       maxYaw);
            pitchOffset = Mathf.Clamp(pitchOffset, -maxPitchDown, maxPitchUp);
        }

        bool isRunningNow = (player != null && player.isRunning);
        if (isRunningNow)
        {
            yawOffset   = Mathf.Lerp(yawOffset,   0f, recenterSpeed * dt);
            pitchOffset = Mathf.Lerp(pitchOffset, 0f, recenterSpeed * dt);
        }

        Vector3 targetEuler = defaultLocalEuler + new Vector3(pitchOffset, yawOffset, 0f);
        Quaternion targetRot = Quaternion.Euler(targetEuler);

        transform.localRotation = Quaternion.Slerp(
            transform.localRotation,
            targetRot,
            rotateSmoothing * dt
        );
    }
}