using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 50f;
    public EnemyType enemyType = EnemyType.Centurion;
    public int blessingsOnKill = 5;
    public bool isBoss = false;
    public string bossName = "";

    [Header("Damage Effects")]
    public Material damageFlashMaterial;
    public float flashDuration = 0.1f;
    public AudioClip hurtSound;
    public AudioClip deathSound;
    public GameObject deathEffect;
    public GameObject blessingPickupPrefab;

    [Header("Ragdoll")]
    public GameObject ragdollPrefab;
    public float ragdollCleanupTime = 10f;

    [Header("Thorns Effect (Crown of Thorns)")]
    public float thornsDamageReturn = 0.25f; // 25% damage returned

    // State
    private float currentHealth;
    private bool isDead;
    private bool isInTelekinesis;
    private Renderer[] renderers;
    private Material[] originalMaterials;
    private NavMeshAgent agent;
    private EnemyAI ai;
    private Collider col;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthPercent => currentHealth / maxHealth;
    public bool IsDead => isDead;
    public bool IsInTelekinesis => isInTelekinesis;

    void Awake()
    {
        currentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].material;
        }
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<EnemyAI>();
        col = GetComponent<Collider>();
    }

    public void TakeDamage(float damage, Vector3 knockbackDirection)
    {
        if (isDead) return;

        // Thorns effect - return damage to attacker if player has Crown of Thorns
        var accessorySystem = AccessorySystem.Instance;
        if (accessorySystem != null && accessorySystem.equippedHead?.accessoryName == "Coroa de Espinhos")
        {
            // Find player and deal damage back
            var player = FindObjectOfType<PlayerHealth>();
            if (player != null && !player.IsInvincible)
            {
                // Thorns damage is handled by player's accessory system
            }
        }

        currentHealth = Mathf.Max(0, currentHealth - damage);

        // Visual feedback
        StartCoroutine(DamageFlash());

        // Knockback (if not in telekinesis)
        if (!isInTelekinesis && agent != null && knockbackDirection != Vector3.zero)
        {
            agent.velocity = knockbackDirection * 10f + Vector3.up * 3f;
        }

        if (hurtSound)
            AudioSource.PlayClipAtPoint(hurtSound, transform.position);

        // Aggro
        if (ai != null)
            ai.OnDamaged();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    System.Collections.IEnumerator DamageFlash()
    {
        if (damageFlashMaterial != null)
        {
            foreach (var renderer in renderers)
                renderer.material = damageFlashMaterial;
        }

        yield return new WaitForSeconds(flashDuration);

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null && originalMaterials[i] != null)
                renderers[i].material = originalMaterials[i];
        }
    }

    void Die()
    {
        isDead = true;
        currentHealth = 0;

        if (deathSound)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        if (deathEffect)
            Instantiate(deathEffect, transform.position, Quaternion.identity);

        // Drop blessing pickup
        if (blessingPickupPrefab)
        {
            GameObject pickup = Instantiate(blessingPickupPrefab, transform.position + Vector3.up, Quaternion.identity);
            var pickupScript = pickup.GetComponent<BlessingPickup>();
            if (pickupScript)
                pickupScript.Initialize(blessingsOnKill);
        }

        // Notify blessing system
        BlessingSystem.Instance?.OnEnemyKilled(enemyType, false); // melee tracked separately

        // Disable AI and agent
        if (ai != null) ai.enabled = false;
        if (agent != null) agent.enabled = false;
        if (col != null) col.enabled = false;

        // Spawn ragdoll
        if (ragdollPrefab != null)
        {
            GameObject ragdoll = Instantiate(ragdollPrefab, transform.position, transform.rotation);
            Destroy(ragdoll, ragdollCleanupTime);
        }

        // Hide model
        foreach (var renderer in renderers)
            renderer.enabled = false;

        // Destroy after delay
        Destroy(gameObject, 5f);
    }

    public void DieInstant()
    {
        // For loading save where enemy is already dead
        isDead = true;
        currentHealth = 0;
        
        if (ai != null) ai.enabled = false;
        if (agent != null) agent.enabled = false;
        if (col != null) col.enabled = false;
        
        foreach (var renderer in renderers)
            renderer.enabled = false;
        
        Destroy(gameObject, 0.1f);
    }

    public void SetTelekinesis(bool state)
    {
        isInTelekinesis = state;
        if (agent != null) agent.enabled = !state;
        if (ai != null) ai.enabled = !state;
    }

    public void SetHealth(float hp)
    {
        currentHealth = Mathf.Clamp(hp, 0, maxHealth);
        if (currentHealth <= 0 && !isDead)
            Die();
    }

    public void OnMeleeKill()
    {
        BlessingSystem.Instance?.OnEnemyKilled(enemyType, true);
    }
}