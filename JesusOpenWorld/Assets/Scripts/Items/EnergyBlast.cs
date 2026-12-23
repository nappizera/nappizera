using UnityEngine;

public class EnergyBlast : MonoBehaviour
{
    [Header("Settings")]
    public float lifetime = 3f;
    public LayerMask hitLayer;
    public GameObject hitEffect;
    public AudioClip hitSound;
    public float explosionRadius = 2f;
    public bool pierceEnemies = false;

    private float damage;
    private float speed;
    private Vector3 direction;
    private int hitCount;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Initialize(float dmg, float spd, Vector3 dir)
    {
        damage = dmg;
        speed = spd;
        direction = dir.normalized;

        rb.linearVelocity = direction * speed;
        transform.forward = direction;

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.contacts[0].point, collision.gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        HandleHit(transform.position, other.gameObject);
    }

    void HandleHit(Vector3 hitPoint, GameObject hitObject)
    {
        if (hitObject.layer == LayerMask.NameToLayer("Player")) return;

        // Damage enemy
        var enemyHealth = hitObject.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, direction);
            
            // Check if melee kill for bonus blessings
            if (enemyHealth.IsDead)
            {
                // This is ranged, so no melee bonus
            }
        }

        // Explosion for area damage
        if (explosionRadius > 0)
        {
            Collider[] hits = Physics.OverlapSphere(hitPoint, explosionRadius, hitLayer);
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null && enemy != enemyHealth)
                {
                    Vector3 explosionDir = (enemy.transform.position - hitPoint).normalized;
                    enemy.TakeDamage(damage * 0.5f, explosionDir);
                }
            }
        }

        // Hit effect
        if (hitEffect)
            Instantiate(hitEffect, hitPoint, Quaternion.LookRotation(-direction));

        if (hitSound)
            AudioSource.PlayClipAtPoint(hitSound, hitPoint);

        if (!pierceEnemies || hitCount > 0)
        {
            Destroy(gameObject);
        }
        hitCount++;
    }

    void OnDrawGizmosSelected()
    {
        if (explosionRadius > 0)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}