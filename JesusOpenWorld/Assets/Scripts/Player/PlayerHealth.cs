using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float invincibilityAfterHit = 1f;
    public Material damageFlashMaterial;
    public float flashDuration = 0.1f;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    [Header("Ragdoll")]
    public GameObject ragdollPrefab;
    public float ragdollCleanupTime = 10f;

    // State
    private float currentHealth;
    private bool isDead;
    private bool isInvincible;
    private float invincibilityEndTime;
    private Renderer[] renderers;
    private Material[] originalMaterials;
    private PlayerController controller;
    private PlayerMiracles miracles;
    private PlayerTunic tunic;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public float HealthPercent => currentHealth / maxHealth;
    public bool IsDead => isDead;
    public bool IsInvincible => isInvincible || (miracles != null && miracles.IsMiracleActive);

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        miracles = GetComponent<PlayerMiracles>();
        tunic = GetComponent<PlayerTunic>();

        currentHealth = maxHealth;
        renderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].material;
        }
    }

    void Update()
    {
        if (isInvincible && Time.time >= invincibilityEndTime)
        {
            isInvincible = false;
        }
    }

    public void TakeDamage(float damage, Vector3 knockbackDirection)
    {
        if (IsDead || IsInvincible) return;

        // Apply tunic defense
        float defenseMultiplier = tunic ? tunic.GetDefenseMultiplier() : 1f;
        float finalDamage = damage * defenseMultiplier;

        currentHealth = Mathf.Max(0, currentHealth - finalDamage);
        
        UIManager.Instance?.UpdateHealthUI(currentHealth, maxHealth);

        // Invincibility frames
        isInvincible = true;
        invincibilityEndTime = Time.time + invincibilityAfterHit;

        // Visual feedback
        StartCoroutine(DamageFlash());

        // Knockback
        if (controller != null && knockbackDirection != Vector3.zero)
        {
            controller.Velocity = knockbackDirection * 10f + Vector3.up * 5f;
        }

        if (hurtSound)
            AudioSource.PlayClipAtPoint(hurtSound, transform.position);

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

        UIManager.Instance?.ShowDeathScreen();

        if (deathSound)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        // Disable player control
        if (controller != null) controller.enabled = false;
        GetComponent<PlayerCombat>().enabled = false;

        // Spawn ragdoll
        if (ragdollPrefab != null)
        {
            GameObject ragdoll = Instantiate(ragdollPrefab, transform.position, transform.rotation);
            Destroy(ragdoll, ragdollCleanupTime);
        }

        // Hide player model
        foreach (var renderer in renderers)
            renderer.enabled = false;

        GetComponent<Collider>().enabled = false;
    }

    public void Resurrect(float healthPercent, float invincibilityTime)
    {
        isDead = false;
        currentHealth = maxHealth * healthPercent;
        
        UIManager.Instance?.UpdateHealthUI(currentHealth, maxHealth);
        UIManager.Instance?.HideDeathScreen();

        // Re-enable player
        if (controller != null) controller.enabled = true;
        GetComponent<PlayerCombat>().enabled = true;

        // Show model
        foreach (var renderer in renderers)
            renderer.enabled = true;

        GetComponent<Collider>().enabled = true;

        // Invincibility after resurrection
        isInvincible = true;
        invincibilityEndTime = Time.time + invincibilityTime;

        // Reset position slightly up to avoid ground stuck
        transform.position += Vector3.up * 2f;
    }

    public void Heal(float amount)
    {
        if (IsDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UIManager.Instance?.UpdateHealthUI(currentHealth, maxHealth);
    }

    // For save system
    public float GetHealth() => currentHealth;
    public void SetHealth(float hp) => currentHealth = Mathf.Clamp(hp, 0, maxHealth);
}