using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BirdAbilities : MonoBehaviour
{
    private BirdData birdData;
    private Rigidbody2D rb;
    private Collider2D birdCollider;
    private Movement movementScript;

    public bool hasUsedAbility = false;
    private bool isHeavyFalling = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        birdCollider = GetComponent<Collider2D>();
        movementScript = GetComponent<Movement>();
    }

    public void Initialize(BirdData data)
    {
        birdData = data;
        hasUsedAbility = false; // Reset just in case
    }

    public void TriggerAbility()
    {
        if (birdData == null || birdData.ability == BirdAbility.None || hasUsedAbility) return;

        hasUsedAbility = true; // Lock it so it only happens once!

        // Play the unique ability sound if assigned!
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBirdSound(AudioManager.Instance.snap);
        }

        switch (birdData.ability)
        {
            case BirdAbility.SonicBoom: TriggerSonicBoom(); break;
            case BirdAbility.StraightDash: TriggerStraightDash(); break;
            case BirdAbility.TNTDelivery: TriggerTNTDelivery(); break;
            case BirdAbility.Split: TriggerSplit(); break;
            case BirdAbility.HeavyFall: TriggerHeavyFall(); break;
        }
    }

    private void TriggerSonicBoom()
    {
        Debug.Log("<color=yellow>[SONIC BOOM]</color> Ability triggered!");

        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(0.05f, 0.25f);
        }

        if (birdData.shockwavePrefab != null)
        {
            GameObject shockwave = Instantiate(birdData.shockwavePrefab, transform.position, transform.rotation);
            Vector3 fixedPos = shockwave.transform.position;
            fixedPos.z = -5f;
            shockwave.transform.position = fixedPos;
        }

        Collider2D[] objectsInRange = Physics2D.OverlapCircleAll(transform.position, birdData.abilityRadius);
        Vector2 birdMovementDir = rb.linearVelocity.normalized;
        int blocksHit = 0;

        foreach (Collider2D obj in objectsInRange)
        {
            if (obj.gameObject == this.gameObject) continue;

            Rigidbody2D objRb = obj.GetComponent<Rigidbody2D>();

            if (objRb != null)
            {
                // Force the block to wake up before we try to push it!
                objRb.WakeUp();

                Vector2 dirToObject = (obj.transform.position - transform.position).normalized;

                // Only blast things roughly in front of the bird
                if (Vector2.Dot(birdMovementDir, dirToObject) > -0.5f)
                {
                    dirToObject.y += 0.8f;
                    dirToObject = dirToObject.normalized;

                    float distance = Vector2.Distance(transform.position, obj.transform.position);
                    float force = 1f - (distance / birdData.abilityRadius);

                    objRb.AddForce(dirToObject * (birdData.abilityPower * 25f) * force, ForceMode2D.Impulse);
                    blocksHit++;
                }
            }
        }

        Debug.Log($"<color=cyan>[SONIC BOOM]</color> Blasted {blocksHit} objects with massive force!");
    }

    private void TriggerStraightDash()
    {
        rb.gravityScale = 0f;
        Vector2 currentDir = rb.linearVelocity.normalized;
        rb.linearVelocity = currentDir * birdData.abilityPower;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBirdSound(AudioManager.Instance.birdYell);
    }

    private void TriggerTNTDelivery()
    {
        if (birdData.tntPrefab != null)
        {
            Vector3 dropPos = transform.position + new Vector3(0, -0.8f, 0);
            GameObject tnt = Instantiate(birdData.tntPrefab, dropPos, Quaternion.identity);

            Collider2D tntCol = tnt.GetComponent<Collider2D>();
            if (birdCollider != null && tntCol != null)
            {
                Physics2D.IgnoreCollision(birdCollider, tntCol);
            }

            Rigidbody2D tntRb = tnt.GetComponent<Rigidbody2D>();
            if (tntRb != null) tntRb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.8f, 0f);

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, birdData.abilityPower);

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.04f, 0.15f); // Quick crisp jolt!
            }
        }
    }

    private void TriggerSplit()
    {
        rb.linearVelocity *= 1.3f;

        Collider2D[] cloneCols = new Collider2D[4];
        cloneCols[0] = SpawnSplitClone(1);
        cloneCols[1] = SpawnSplitClone(-1);
        cloneCols[2] = SpawnSplitClone(2);
        cloneCols[3] = SpawnSplitClone(-2);

        // Prevent clones from colliding with each other mid-air
        for (int i = 0; i < cloneCols.Length; i++)
        {
            for (int j = i + 1; j < cloneCols.Length; j++)
            {
                if (cloneCols[i] != null && cloneCols[j] != null)
                {
                    Physics2D.IgnoreCollision(cloneCols[i], cloneCols[j]);
                }
            }
        }

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBirdSound(AudioManager.Instance.birdYell);
    }

    private Collider2D SpawnSplitClone(int directionMultiplier)
    {
        Vector3 offset = new Vector3(0, directionMultiplier * 0.8f, 0);

        GameObject clone;
        Movement.isSpawningClone = true;
        try
        {
            clone = Instantiate(this.gameObject, transform.position + offset, transform.rotation);
        }
        finally
        {
            Movement.isSpawningClone = false;
        }

        // Disable scripts clones don't need (fixes lag spike & extra Update loops)
        DottedTrajectory cloneTrajectory = clone.GetComponent<DottedTrajectory>();
        if (cloneTrajectory != null) cloneTrajectory.enabled = false;

        Zoom cloneZoom = clone.GetComponent<Zoom>();
        if (cloneZoom != null) cloneZoom.enabled = false;

        BirdTrail cloneTrail = clone.GetComponent<BirdTrail>();
        if (cloneTrail != null) cloneTrail.enabled = false;

        // Setup Movement for clone
        Movement cloneScript = clone.GetComponent<Movement>();
        cloneScript.isClone = true;
        cloneScript.isFlying = true;
        cloneScript.enabled = true;

        // Setup Abilities for clone so it can't split again!
        BirdAbilities cloneAbilities = clone.GetComponent<BirdAbilities>();
        if (cloneAbilities != null) cloneAbilities.hasUsedAbility = true;

        Rigidbody2D cloneRb = clone.GetComponent<Rigidbody2D>();
        cloneRb.bodyType = RigidbodyType2D.Dynamic;
        cloneRb.gravityScale = movementScript.DefaultGravity;

        // Fan out by ±8° and ±16° so clones arc naturally instead of falling in a stiff vertical line
        Vector2 newVelocity = Quaternion.Euler(0, 0, directionMultiplier * 8f) * rb.linearVelocity;
        cloneRb.linearVelocity = newVelocity;
        cloneRb.WakeUp();

        Collider2D cloneCol = clone.GetComponent<Collider2D>();
        if (birdCollider != null && cloneCol != null)
        {
            Physics2D.IgnoreCollision(birdCollider, cloneCol);
        }

        return cloneCol;
    }

    private void TriggerHeavyFall()
    {
        isHeavyFalling = true; // Arm the ground pound!
        rb.linearVelocity = new Vector2(0f, -birdData.abilityPower);
        rb.gravityScale = movementScript.DefaultGravity * 3f;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // When the meteor dive hits ANY object or ground... SHAKE THE EARTH!
        if (isHeavyFalling)
        {
            isHeavyFalling = false; // Disarm

            if (CameraShake.Instance != null)
            {
                CameraShake.Instance.Shake(0.12f, 0.35f); // Thunderous slam shake!
            }
        }
    }

    // ==========================================
    // DEBUG TOOLS
    // ==========================================
    private void OnDrawGizmosSelected()
    {
        // Draw a red wire sphere in the Scene View to show the exact size of the Sonic Boom blast!
        if (birdData != null && birdData.ability == BirdAbility.SonicBoom)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, birdData.abilityRadius);
        }
    }
}