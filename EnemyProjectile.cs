using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [Header("Settings")]
    public float lifetime = 5f;
    public LayerMask hitLayer;
    public GameObject hitEffect;
    public AudioClip hitSound;

    private float damage;
    private float speed;
    private Vector3 direction;
    private GameObject owner;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Initialize(float dmg, float spd, Vector3 dir, GameObject ownerObj)
    {
        damage = dmg;
        speed = spd;
        direction = dir.normalized;
        owner = ownerObj;

        rb.linearVelocity = direction * speed;
        transform.forward = direction;

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (owner != null && collision.gameObject == owner) return;

        // Check if hit player
        var playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsInvincible)
        {
            playerHealth.TakeDamage(damage, direction);
        }

        // Hit effect
        if (hitEffect)
            Instantiate(hitEffect, transform.position, Quaternion.LookRotation(-direction));

        if (hitSound)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);

        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.gameObject == owner) return;

        var playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null && !playerHealth.IsInvincible)
        {
            playerHealth.TakeDamage(damage, direction);
            
            if (hitEffect)
                Instantiate(hitEffect, transform.position, Quaternion.LookRotation(-direction));
            
            if (hitSound)
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            
            Destroy(gameObject);
        }
    }
}