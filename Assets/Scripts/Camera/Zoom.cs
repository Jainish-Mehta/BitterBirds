using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem; // <-- Required for mouse/touch input

public class Zoom : MonoBehaviour
{
    [Header("Manual Zoom Settings")]
    [Tooltip("Closest you can manually zoom in")]
    [SerializeField] private float minManualZoom = 14f;
    [Tooltip("Furthest you can manually zoom out")]
    [SerializeField] private float maxManualZoom = 21f;
    [SerializeField] private float scrollSensitivity = 1f;
    [SerializeField] private float pinchSensitivity = 0.05f;

    [Header("Cinematic Zoom Settings")]
    [Tooltip("The starting baseline. (Will change when you scroll)")]
    [SerializeField] private float idleZoom = 21f;
    [SerializeField] private float maxAimingZoom = 25f;
    [SerializeField] private float maxFlyingZoom = 32f;
    [SerializeField] private float zoomSpeed = 6f;

    [Header("Velocity Settings")]
    [SerializeField] private float minSpeedForZoom = 2f;
    [SerializeField] private float maxSpeedForZoom = 15f;

    private CinemachineCamera cineCam;
    private Rigidbody2D rb;
    private Movement movementScript;
    private float currentZoom;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<Movement>();

        GameObject camObj = GameObject.Find("CinemachineCamera");
        if (camObj != null)
        {
            cineCam = camObj.GetComponent<CinemachineCamera>();
            currentZoom = idleZoom;

            // Force camera to start at the exact idle zoom
            var lens = cineCam.Lens;
            lens.OrthographicSize = idleZoom;
            cineCam.Lens = lens;
            if (Camera.main != null) Camera.main.orthographicSize = idleZoom;
        }
    }

    void Update()
    {
        if (cineCam == null) return;
        if (Time.timeScale == 0f) return; // Don't zoom if paused!

        if (movementScript != null)
        {
            if (!movementScript.enabled) return;
            if (movementScript.isClone) return;
        }

        // ====================================================
        // 1. MANUAL ZOOM INPUT (Only adjusts the baseline 14-21)
        // ====================================================
        bool isInteracting = movementScript != null && (movementScript.isDragging || movementScript.isFlying);

        if (!isInteracting)
        {
            // --- PC/TRACKPAD SCROLL ---
            if (Mouse.current != null)
            {
                float scroll = Mouse.current.scroll.y.ReadValue();
                if (scroll != 0)
                {
                    // If your scroll outputs 1 and -1, we just multiply it directly by sensitivity!
                    // If it moves too fast, lower scrollSensitivity in the Inspector.
                    idleZoom -= scroll * scrollSensitivity;

                    // Clamp it instantly so we can see the exact result in the log
                    idleZoom = Mathf.Clamp(idleZoom, minManualZoom, maxManualZoom);

                    Debug.Log($"<color=orange>Scrolled:</color> {scroll} | <color=green>New Zoom Target:</color> {idleZoom}");
                }
            }

            // --- MOBILE PINCH TO ZOOM ---
            if (Touchscreen.current != null && Touchscreen.current.touches.Count == 2)
            {
                var t0 = Touchscreen.current.touches[0];
                var t1 = Touchscreen.current.touches[1];

                if (t0.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved ||
                    t1.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Moved)
                {
                    Vector2 prevPos0 = t0.position.ReadValue() - t0.delta.ReadValue();
                    Vector2 prevPos1 = t1.position.ReadValue() - t1.delta.ReadValue();

                    float prevMagnitude = (prevPos0 - prevPos1).magnitude;
                    float currentMagnitude = (t0.position.ReadValue() - t1.position.ReadValue()).magnitude;

                    idleZoom -= (currentMagnitude - prevMagnitude) * pinchSensitivity;
                    idleZoom = Mathf.Clamp(idleZoom, minManualZoom, maxManualZoom);
                }
            }
        }

        // ====================================================
        // 2. CALCULATE CINEMATIC ZOOM
        // ====================================================
        float dragZoom = idleZoom;
        float stretch = 0f;

        if (movementScript != null && movementScript.isDragging)
        {
            stretch = movementScript.GetStretchRatio();

            // Make sure aiming zoom is never smaller than our manual zoom!
            float targetAiming = Mathf.Max(idleZoom, maxAimingZoom);
            dragZoom = Mathf.Lerp(idleZoom, targetAiming, stretch);
        }

        float flightZoom = idleZoom;
        float speed = 0f;

        if (movementScript != null && movementScript.isFlying && rb != null)
        {
            speed = rb.linearVelocity.magnitude;
            float speedPercentage = Mathf.InverseLerp(minSpeedForZoom, maxSpeedForZoom, speed);

            // Make sure flight zoom is never smaller than our manual zoom!
            float targetFlying = Mathf.Max(idleZoom, maxFlyingZoom);
            flightZoom = Mathf.Lerp(idleZoom, targetFlying, speedPercentage);
        }

        // Take the widest zoom requirement
        float targetZoom = Mathf.Max(dragZoom, flightZoom);

        // ====================================================
        // 3. APPLY SMOOTH TRANSITION
        // ====================================================
        currentZoom = Mathf.Lerp(currentZoom, targetZoom, Time.deltaTime * zoomSpeed);

        var lens = cineCam.Lens;
        lens.OrthographicSize = currentZoom;
        cineCam.Lens = lens;

        if (Camera.main != null)
        {
            Camera.main.orthographicSize = currentZoom;
        }
    }
}