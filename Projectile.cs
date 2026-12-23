using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Settings")]
    public float lifetime = 5f;
    public LayerMask hitLayer;
    public GameObject hitEffect;
    public AudioClip hitSound;
    public float explosionRadius = 0f; // For bazooka
    public bool isPlasma = false; // Pierces enemies

    private float damage;
    private float range;
    private Vector3 direction;
    private Vector3 startPosition;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Initialize(float dmg, float rng, Vector3 dir)
    {
        damage = dmg;
        range = rng;
        direction = dir.normalized;
        startPosition = transform.position;

        rb.linearVelocity = direction * 100f; // Fast projectile
        transform.forward = direction;

        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Check range
        if (Vector3.Distance(startPosition, transform.position) > range)
        {
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleHit(collision.contacts[0].point, collision.gameObject);
    }

    void HandleHit(Vector3 hitPoint, GameObject hitObject)
    {
        if (hitObject.layer == LayerMask.NameToLayer("Player")) return;

        // Damage enemy
        var enemyHealth = hitObject.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, direction);
        }

        // Explosion (Bazooka)
        if (explosionRadius > 0)
        {
            Collider[] hits = Physics.OverlapSphere(hitPoint, explosionRadius, hitLayer);
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null && enemy != enemyHealth)
                {
                    Vector3 explosionDir = (enemy.transform.position - hitPoint).normalized;
                    enemy.TakeDamage(damage, explosionDir);
                    
                    // Knockback
                    var rb = enemy.GetComponent<Rigidbody>();
                    if (rb != null)
                        rb.AddExplosionForce(damage * 2f, hitPoint, explosionRadius, 2f, ForceMode.Impulse);
                }
            }
        }

        // Hit effect
        if (hitEffect)
            Instantiate(hitEffect, hitPoint, Quaternion.LookRotation(-direction));

        if (hitSound)
            AudioSource.PlayClipAtPoint(hitSound, hitPoint);

        // Plasma pierces
        if (!isPlasma)
        {
            Destroy(gameObject);
        }
    }
}