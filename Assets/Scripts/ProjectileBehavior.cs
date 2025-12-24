using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    public float rotationSpeed;
    public int damage;
    public bool isAltProjectile;

    private bool isReturning = false;
    private Rigidbody2D rb;
    private Transform bossTransform;

    public void Init(float rotSpeed, float lifetime, int dmg, bool isAlt, Transform boss)
    {
        rotationSpeed = rotSpeed;
        damage = dmg;
        isAltProjectile = isAlt;
        bossTransform = boss;

        rb = GetComponent<Rigidbody2D>();

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (rotationSpeed != 0)
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Hit player
        if (collision.CompareTag("Player"))
        {
            PlayerHealth hp = collision.GetComponent<PlayerHealth>();
            if (hp != null)
                hp.TakeDamage(damage);

            if (isAltProjectile && !isReturning)
            {
                isReturning = true;
                Vector2 dir = (bossTransform.position - transform.position).normalized;
                rb.linearVelocity = dir * rb.linearVelocity.magnitude;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Hit boss (only when returning)
        if (isAltProjectile && isReturning && collision.transform == bossTransform)
        {
            BossHealth bossHealth = bossTransform.GetComponent<BossHealth>();
            if (bossHealth != null)
                bossHealth.TakeDamage(33);

            Destroy(gameObject);
        }
    }
}
