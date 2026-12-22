using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private CinemachinePositionComposer composer;
    private float shakeTimer = 0f;
    private float totalDuration = 0f;
    private float shakeIntensity = 0f;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        GameObject camObj = GameObject.Find("CinemachineCamera");
        if (camObj != null)
        {
            composer = camObj.GetComponent<CinemachinePositionComposer>();
        }
    }

    public void Shake(float intensity = 0.05f, float duration = 0.3f)
    {
        // Pick whichever shake is bigger so small shakes don't override TNT!
        shakeIntensity = Mathf.Max(shakeIntensity, intensity);
        totalDuration = Mathf.Max(totalDuration, duration);
        shakeTimer = totalDuration;
    }

    private Vector2 lastOffset = Vector2.zero;

    private void LateUpdate()
    {
        if (composer == null) return;

        // Undo the previous frame's shake offset so the camera never drifts
        if (lastOffset != Vector2.zero)
        {
            composer.Composition.ScreenPosition -= lastOffset;
            lastOffset = Vector2.zero;
        }

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;

            float currentPower = shakeIntensity * Mathf.Max(0f, shakeTimer / totalDuration);
            lastOffset = Random.insideUnitCircle * currentPower;
            composer.Composition.ScreenPosition += lastOffset;
        }
        else
        {
            shakeIntensity = 0f; // Reset when finished
        }
    }
}