using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Data")]
    public EnemyData enemyData;

    [Header("Physics Tuning")]
    public float fragility = 3f;


    [SerializeField] private GameObject poof;
    private bool isDead = false;

    private float currentHealth;
    private Animator anim;
    private bool hasRoarParam, hasHurtParam, hasDamagedParam;
    private float nextRoarTime;

    private void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (enemyData != null)
        {
            currentHealth = enemyData.maxHealth;
            sr.sprite = enemyData.defaultSprite;
            gameObject.name = enemyData.enemyName;
        }
        else
        {
            Debug.LogError("Enemy is missing its EnemyData!");
        }

        anim = GetComponent<Animator>();
        if (anim != null)
        {
            foreach (var p in anim.parameters)
            {
                if (p.name == "Roar") hasRoarParam = true;
                if (p.name == "Hurt") hasHurtParam = true;
                if (p.name == "IsDamaged") hasDamagedParam = true;
            }
            nextRoarTime = Time.time + Random.Range(3f, 6f);
        }
    }

    private void Update()
    {
        if (isDead || anim == null || !hasRoarParam) return;
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        if (Time.time >= nextRoarTime)
        {
            anim.SetTrigger("Roar");
            nextRoarTime = Time.time + Random.Range(4f, 8f);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance != null && !GameManager.Instance.hasBirdLaunched) return;
        if (GameManager.Instance != null && GameManager.Instance.isWinScreenVisible) return;

        float impactSpeed = collision.relativeVelocity.magnitude;

        if (impactSpeed > 1.0f)
        {
            if (AudioManager.Instance != null && enemyData != null && enemyData.damagedSound != null)
            {
                // Play specific pig damaged sound from EnemyData at 40% volume
                AudioManager.Instance.PlaySound(enemyData.damagedSound, 0.4f);
            }
        }

        // 2. DEAL DAMAGE
        if (impactSpeed > 1.5f)
        {
            float incomingMass = 1f;
            if (collision.rigidbody != null)
            {
                incomingMass = collision.rigidbody.mass;
            }

            float damageAmount = impactSpeed * incomingMass * fragility;
            TakeDamage(damageAmount);
        }
    }

    private void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth > 0 && anim != null)
        {
            if (hasDamagedParam && enemyData != null && currentHealth <= enemyData.maxHealth * 0.5f)
                anim.SetBool("IsDamaged", true);

            if (hasHurtParam)
                anim.SetTrigger("Hurt");
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (poof != null)
        {
            GameObject effect = Instantiate(poof, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        if (AudioManager.Instance != null && enemyData != null && enemyData.popSound != null)
        {
            AudioManager.Instance.PlaySound(enemyData.popSound, 0.4f);
        }

        if (GameManager.Instance != null && enemyData != null)
        {
            // Send the name, true (it IS an enemy), points, position, and custom color!
            GameManager.Instance.RegisterScoreHit(enemyData.enemyName, true, enemyData.pointValue, transform.position, enemyData.scoreTextColor);

            GameManager.Instance.PigDestroyed(gameObject.name);
        }

        Destroy(gameObject);
    }
}