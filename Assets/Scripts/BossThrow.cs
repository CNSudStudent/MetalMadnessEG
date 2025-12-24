using UnityEngine;

public class BossThrow : MonoBehaviour
{
    [Header("Projectile Prefabs")]
    public GameObject sawbladePrefab;
    public GameObject altProjectilePrefab;

    [Header("Throw Settings")]
    public Transform throwPoint;
    public float throwForce = 10f;
    public float throwInterval = 2f;

    [Header("Spawn Chances")]
    [Range(0f, 1f)]
    public float altSpawnChance = 0.1f;

    [Header("Sawblade Settings")]
    public float sawRotationSpeed = 360f;
    public float sawLifetime = 5f;
    public int sawDamage = 10;

    [Header("Alt Projectile Settings")]
    public float altRotationSpeed = 0f;
    public float altLifetime = 5f;
    public int altDamage = 10;

    private Transform player;
    private float timer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        timer = throwInterval;
    }

    void Update()
    {
        if (player == null) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            ThrowRandomProjectile();
            timer = throwInterval;
        }
    }

    void ThrowRandomProjectile()
    {
        if (Random.value < altSpawnChance)
            ThrowAltProjectile();
        else
            ThrowSawblade();
    }

    void ThrowSawblade()
    {
        GameObject proj = Instantiate(sawbladePrefab, throwPoint.position, Quaternion.identity);

        Vector2 dir = (player.position - throwPoint.position).normalized;
        proj.GetComponent<Rigidbody2D>().linearVelocity = dir * throwForce;

        ProjectileBehavior behavior = proj.AddComponent<ProjectileBehavior>();
        behavior.Init(sawRotationSpeed, sawLifetime, sawDamage, false, transform);
    }

    void ThrowAltProjectile()
    {
        GameObject proj = Instantiate(altProjectilePrefab, throwPoint.position, Quaternion.identity);

        Vector2 dir = (player.position - throwPoint.position).normalized;
        proj.GetComponent<Rigidbody2D>().linearVelocity = dir * throwForce;

        ProjectileBehavior behavior = proj.AddComponent<ProjectileBehavior>();
        behavior.Init(altRotationSpeed, altLifetime, altDamage, true, transform);
    }
}
