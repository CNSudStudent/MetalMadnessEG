using UnityEngine;
using System.Collections;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 99;
    private int currentHealth;

    [Header("Hit Effects")]
    public float hitStunDuration = 2f;
    public Color hitColor = Color.red;

    [Header("Death Effects")]
    public float shakeDuration = 3f;
    public float shakeStrength = 0.1f;
    public Color deathColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private BossThrow bossThrow;
    private Vector3 originalPosition;
    private bool isDead = false;
    private bool isStunned = false;

    void Start()
    {
        currentHealth = maxHealth;

        spriteRenderer = GetComponent<SpriteRenderer>();
        bossThrow = GetComponent<BossThrow>();
        originalPosition = transform.position;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (currentHealth > 0)
        {
            // Normal hit reaction
            if (!isStunned)
                StartCoroutine(HitReaction());
        }
        else
        {
            // Death sequence
            if (!isDead)
                StartCoroutine(DeathSequence());
        }
    }

    IEnumerator HitReaction()
    {
        isStunned = true;

        // Stop boss attacks
        if (bossThrow != null)
            bossThrow.enabled = false;

        // Turn red
        if (spriteRenderer != null)
            spriteRenderer.color = hitColor;

        yield return new WaitForSeconds(hitStunDuration);

        // Restore color
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        // Resume attacks
        if (bossThrow != null)
            bossThrow.enabled = true;

        isStunned = false;
    }

    IEnumerator DeathSequence()
    {
        isDead = true;

        // Stop boss attacks
        if (bossThrow != null)
            bossThrow.enabled = false;

        // Turn red
        if (spriteRenderer != null)
            spriteRenderer.color = deathColor;

        float elapsed = 0f;

        // Shake for shakeDuration seconds
        while (elapsed < shakeDuration)
        {
            Vector2 offset = Random.insideUnitCircle * shakeStrength;
            transform.position = originalPosition + new Vector3(offset.x, offset.y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Reset position
        transform.position = originalPosition;

        // Destroy boss
        Destroy(gameObject);
    }
}
