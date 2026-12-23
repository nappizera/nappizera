using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class TunicLevel
{
    public int level;
    public string name;
    public int blessingsRequired;
    public float defenseBonus;      // Percentage
    public float agilityBonus;      // Percentage
    public float stealthMultiplier; // 1 = normal, 0.33 = 3x harder to detect
    public bool hasExplosion;       // Level 6+
    public bool canFly;             // Level 7
    public Color tunicColor;
    public GameObject visualPrefab; // Optional custom model
}

public class PlayerTunic : MonoBehaviour
{
    [Header("Tunic Levels Configuration")]
    public List<TunicLevel> tunicLevels = new List<TunicLevel>();

    [Header("Visual")]
    public Renderer tunicRenderer;
    public Material[] tunicMaterials; // Index = level - 1
    public ParticleSystem explosionEffect;
    public AudioClip explosionSound;

    [Header("Explosion (Level 6+)")]
    public float explosionRadius = 5f;
    public float explosionForce = 20f;
    public float explosionDamage = 30f;
    public float explosionCooldown = 60f;
    public float lowEnergyThreshold = 0.2f; // 20%

    // State
    private int currentLevel = 1;
    private float lastExplosionTime;
    private BlessingSystem blessings;
    private PlayerMiracles miracles;
    private PlayerController controller;
    private PlayerHealth health;

    public int CurrentLevel => currentLevel;
    public TunicLevel CurrentTunicData => currentLevel > 0 && currentLevel <= tunicLevels.Count ? tunicLevels[currentLevel - 1] : null;

    void Awake()
    {
        blessings = BlessingSystem.Instance;
        miracles = GetComponent<PlayerMiracles>();
        controller = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();

        SetupDefaultLevels();
        UpdateTunicVisual(1);
    }

    void SetupDefaultLevels()
    {
        if (tunicLevels.Count > 0) return;

        tunicLevels = new List<TunicLevel>
        {
            new TunicLevel { level = 1, name = "Túnica Surrada", blessingsRequired = 0, defenseBonus = 0.10f, agilityBonus = 0f, stealthMultiplier = 1f, hasExplosion = false, canFly = false, tunicColor = new Color(0.4f, 0.3f, 0.2f) },
            new TunicLevel { level = 2, name = "Túnica Remendada", blessingsRequired = 50, defenseBonus = 0.20f, agilityBonus = 0.15f, stealthMultiplier = 1f, hasExplosion = false, canFly = false, tunicColor = new Color(0.5f, 0.35f, 0.25f) },
            new TunicLevel { level = 3, name = "Túnica de Discípulo", blessingsRequired = 150, defenseBonus = 0.35f, agilityBonus = 0.25f, stealthMultiplier = 1f, hasExplosion = false, canFly = false, tunicColor = new Color(0.6f, 0.4f, 0.3f) },
            new TunicLevel { level = 4, name = "Túnica Abençoada", blessingsRequired = 300, defenseBonus = 0.50f, agilityBonus = 0.35f, stealthMultiplier = 1f, hasExplosion = false, canFly = false, tunicColor = new Color(0.7f, 0.5f, 0.35f) },
            new TunicLevel { level = 5, name = "Túnica Sagrada", blessingsRequired = 500, defenseBonus = 0.65f, agilityBonus = 0.50f, stealthMultiplier = 0.33f, hasExplosion = false, canFly = false, tunicColor = new Color(0.8f, 0.7f, 0.5f) },
            new TunicLevel { level = 6, name = "Túnica Celestial", blessingsRequired = 800, defenseBonus = 0.75f, agilityBonus = 0.60f, stealthMultiplier = 0.33f, hasExplosion = true, canFly = false, tunicColor = new Color(0.9f, 0.9f, 0.7f) },
            new TunicLevel { level = 7, name = "Túnica Divina", blessingsRequired = 1200, defenseBonus = 0.85f, agilityBonus = 0.75f, stealthMultiplier = 0.33f, hasExplosion = true, canFly = true, tunicColor = Color.white }
        };
    }

    void Update()
    {
        CheckLevelUp();
        CheckExplosionTrigger();
    }

    void CheckLevelUp()
    {
        int targetLevel = currentLevel;
        for (int i = tunicLevels.Count - 1; i >= 0; i--)
        {
            if (blessings.TotalBlessings >= tunicLevels[i].blessingsRequired)
            {
                targetLevel = tunicLevels[i].level;
                break;
            }
        }

        if (targetLevel != currentLevel)
        {
            LevelUp(targetLevel);
        }
    }

    void LevelUp(int newLevel)
    {
        currentLevel = newLevel;
        UpdateTunicVisual(newLevel);
        
        // Notify other systems
        controller?.OnTunicLevelChanged(newLevel);
        miracles?.OnTunicLevelChanged(newLevel);
        
        Debug.Log($"Túnica evoluiu para Nível {newLevel}: {CurrentTunicData?.name}");
        
        // Screen flash effect
        if (UIManager.Instance)
            UIManager.Instance.ShowNotification($"Túnica Evoluída: {CurrentTunicData?.name}!", 3f);
    }

    void UpdateTunicVisual(int level)
    {
        if (tunicRenderer && tunicMaterials != null && level - 1 < tunicMaterials.Length)
        {
            tunicRenderer.material = tunicMaterials[level - 1];
        }
        else if (tunicRenderer)
        {
            tunicRenderer.material.color = CurrentTunicData?.tunicColor ?? Color.white;
        }

        // Update accessories visibility based on level
        UpdateAccessoriesVisibility();
    }

    void UpdateAccessoriesVisibility()
    {
        // Accessories are handled by AccessorySystem, just notify
        AccessorySystem.Instance?.OnTunicLevelChanged(currentLevel);
    }

    void CheckExplosionTrigger()
    {
        if (!CurrentTunicData?.hasExplosion ?? true) return;
        if (Time.time < lastExplosionTime + explosionCooldown) return;
        if (miracles == null) return;

        float energyPercent = miracles.CurrentEnergy / miracles.MaxEnergy;
        if (energyPercent <= lowEnergyThreshold)
        {
            TriggerExplosion();
        }
    }

    void TriggerExplosion()
    {
        lastExplosionTime = Time.time;

        if (explosionEffect)
            explosionEffect.Play();
        
        if (explosionSound)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);

        // Damage and push enemies
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, LayerMask.GetMask("Enemy"));
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(explosionDamage, (enemy.transform.position - transform.position).normalized);
                
                var rb = enemy.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, 2f, ForceMode.Impulse);
                }
            }
        }

        // Visual feedback
        if (UIManager.Instance)
            UIManager.Instance.ShowNotification("EXPLOSÃO DIVINA!", 2f);
    }

    public float GetDefenseMultiplier()
    {
        return 1f - CurrentTunicData?.defenseBonus ?? 0f;
    }

    public float GetAgilityMultiplier()
    {
        return 1f + CurrentTunicData?.agilityBonus ?? 0f;
    }

    public float GetStealthMultiplier()
    {
        return CurrentTunicData?.stealthMultiplier ?? 1f;
    }

    public float GetDamageMultiplier()
    {
        // Damage scales with tunic level
        return 1f + (currentLevel - 1) * 0.15f;
    }

    public bool CanFly()
    {
        return CurrentTunicData?.canFly ?? false;
    }

    public int GetBlessingsForNextLevel()
    {
        if (currentLevel >= tunicLevels.Count) return 0;
        return tunicLevels[currentLevel].blessingsRequired - blessings.TotalBlessings;
    }

    // Called when loading save
    public void SetLevel(int level)
    {
        currentLevel = Mathf.Clamp(level, 1, tunicLevels.Count);
        UpdateTunicVisual(currentLevel);
    }
}