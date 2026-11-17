using UnityEngine;
using System.Collections.Generic;

public class GlobalWindManager : MonoBehaviour
{
    public static GlobalWindManager Instance;

    [Header("Horizontal Wind Swings (Left <-> Right)")]
    [Tooltip("Maximum force when blowing at peak gust")]
    public float maxHorizontalWind = 2.5f;
    [Tooltip("How fast the wind swings from Left to Right")]
    public float swingSpeed = 0.3f;

    [Header("Vertical Turbulence (Up / Down Drafts)")]
    [Tooltip("Gentle updrafts and downdrafts")]
    public float maxVerticalTurbulence = 0.8f;
    public float turbulenceSpeed = 0.5f;

    private Vector2 currentWindVector;
    private List<Rigidbody2D> floatingObjects = new List<Rigidbody2D>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        FindAllWindReceivers();
    }

    public void FindAllWindReceivers()
    {
        floatingObjects.Clear();
        Rigidbody2D[] allBodies = Object.FindObjectsByType<Rigidbody2D>(FindObjectsInactive.Exclude);
        foreach (Rigidbody2D rb in allBodies)
        {
            if (rb.gravityScale < 0) floatingObjects.Add(rb);
        }
    }

    private void FixedUpdate()
    {
        // ==============================================================
        // 1. MULTI-DIRECTIONAL PERLIN WIND SWINGS
        // ==============================================================
        // Subtracting 0.5f makes the math swing naturally from NEGATIVE (Left) to POSITIVE (Right)!
        float horizontalNoise = (Mathf.PerlinNoise(Time.time * swingSpeed, 0f) - 0.5f) * 2f;
        float windX = horizontalNoise * maxHorizontalWind;

        // Vertical turbulence (natural air pockets)
        float verticalNoise = (Mathf.PerlinNoise(0f, Time.time * turbulenceSpeed) - 0.5f) * 2f;
        float windY = verticalNoise * maxVerticalTurbulence;

        currentWindVector = new Vector2(windX, windY);

        // 2. CLEAN UP & APPLY TO ALL FLOATING OBJECTS
        floatingObjects.RemoveAll(item => item == null);

        foreach (Rigidbody2D rb in floatingObjects)
        {
            if (rb.bodyType == RigidbodyType2D.Dynamic)
            {
                rb.AddForce(currentWindVector, ForceMode2D.Force);
            }
        }
    }

    public Vector2 GetCurrentWind() => currentWindVector;
}