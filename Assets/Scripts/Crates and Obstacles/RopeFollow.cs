using UnityEngine;

public class RopeFollow : MonoBehaviour
{
    [HideInInspector] public Transform connectedPlank;
    [HideInInspector] public Vector2 localKnotOffset;

    private Transform balloonParent;

    void Awake()
    {
        // Remember our parent balloon
        balloonParent = transform.parent;
    }

    void LateUpdate()
    {
        // 1. If the balloon is popped, DELETE THE ROPE IMMEDIATELY!
        if (balloonParent == null)
        {
            Destroy(gameObject);
            return;
        }

        // 2. CASE A: Plank is ALIVE -> Stretch between Balloon and Plank!
        if (connectedPlank != null && connectedPlank.gameObject.activeInHierarchy)
        {
            Vector3 balloonBottom = balloonParent.position + new Vector3(0, -0.4f, 0);
            Vector3 plankKnot = connectedPlank.TransformPoint(localKnotOffset);

            transform.position = (balloonBottom + plankKnot) / 2f;
            Vector3 direction = balloonBottom - plankKnot;
            transform.up = direction.normalized;
        }
        // 3. CASE B: Plank is DESTROYED -> Dangle straight down under the balloon!
        else
        {
            // Hang 1 unit straight down below the balloon as it flies to the sky!
            Vector3 balloonBottom = balloonParent.position + new Vector3(0, -0.4f, 0);
            transform.position = balloonBottom + new Vector3(0, -1.0f, 0);
            transform.rotation = Quaternion.identity;
        }
    }
}