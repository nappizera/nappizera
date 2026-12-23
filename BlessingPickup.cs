using UnityEngine;

public class BlessingPickup : MonoBehaviour
{
    [Header("Settings")]
    public float rotateSpeed = 90f;
    public float bobHeight = 0.3f;
    public float bobSpeed = 2f;
    public float pickupRange = 1.5f;
    public ParticleSystem pickupEffect;
    public AudioClip pickupSound;
    public int baseValue = 5;

    private int value;
    private Vector3 startPos;
    private float timer;

    public void Initialize(int val)
    {
        value = val;
        startPos = transform.position;
    }

    void Update()
    {
        // Rotation
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        // Bobbing
        timer += Time.deltaTime;
        transform.position = startPos + Vector3.up * Mathf.Sin(timer * bobSpeed) * bobHeight;

        // Check for player pickup
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.transform.position);
            if (dist <= pickupRange)
            {
                // Magnet effect
                Vector3 dir = (player.transform.position - transform.position).normalized;
                transform.position = Vector3.MoveTowards(transform.position, player.transform.position, 10f * Time.deltaTime);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Pickup();
        }
    }

    void Pickup()
    {
        BlessingSystem.Instance?.AddBlessings(value, "Coleta");

        if (pickupEffect)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);
    }
}