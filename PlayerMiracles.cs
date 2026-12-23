using UnityEngine;

public class PlayerMiracles : MonoBehaviour
{
    [Header("Miracle (Invincibility)")]
    public float miracleDuration = 5f;
    public float miracleCooldown = 30f;
    public int miracleBlessingCost = 10;
    public Material miracleMaterial; // White/gold shader
    public ParticleSystem miracleEffect;
    public AudioClip miracleActivateSound;
    public AudioClip miracleDeactivateSound;

    [Header("Energy System")]
    public float maxEnergy = 100f;
    public float energyRegenRate = 5f; // per second
    public float energyRegenDelay = 3f; // seconds after use before regen starts

    [Header("Resurrection")]
    public int resurrectionBlessingCost = 20;
    public float resurrectionHealthPercent = 0.5f;
    public float resurrectionInvincibilityTime = 3f;
    public ParticleSystem resurrectionEffect;
    public AudioClip resurrectionSound;

    // State
    private float currentEnergy;
    private bool isMiracleActive;
    private float miracleEndTime;
    private float lastMiracleTime;
    private float lastEnergyUseTime;
    private Renderer[] playerRenderers;
    private Material[] originalMaterials;
    private PlayerHealth health;
    private PlayerTunic tunic;
    private BlessingSystem blessings;

    public float CurrentEnergy => currentEnergy;
    public float MaxEnergy => maxEnergy;
    public float EnergyPercent => currentEnergy / maxEnergy;
    public bool IsMiracleActive => isMiracleActive;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        tunic = GetComponent<PlayerTunic>();
        blessings = BlessingSystem.Instance;

        currentEnergy = maxEnergy;
        
        // Cache renderers for miracle visual
        playerRenderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[playerRenderers.Length];
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            originalMaterials[i] = playerRenderers[i].material;
        }
    }

    void Update()
    {
        HandleMiracleInput();
        HandleMiracleTimer();
        HandleEnergyRegen();
        HandleResurrectionInput();
    }

    void HandleMiracleInput()
    {
        if (Input.GetKeyDown(KeyCode.M) && !isMiracleActive && Time.time >= lastMiracleTime + miracleCooldown)
        {
            if (blessings.SpendBlessings(miracleBlessingCost))
            {
                ActivateMiracle();
            }
            else
            {
                UIManager.Instance?.ShowNotification($"Bênçãos insuficientes! Precisa de {miracleBlessingCost}", 2f);
            }
        }
    }

    void ActivateMiracle()
    {
        isMiracleActive = true;
        miracleEndTime = Time.time + miracleDuration;
        lastMiracleTime = Time.time;

        // Visual effect
        if (miracleMaterial != null)
        {
            foreach (var renderer in playerRenderers)
            {
                renderer.material = miracleMaterial;
            }
        }

        if (miracleEffect)
            miracleEffect.Play();

        if (miracleActivateSound)
            AudioSource.PlayClipAtPoint(miracleActivateSound, transform.position);

        UIManager.Instance?.ShowNotification("MILAGRE ATIVADO - IMORTAL!", miracleDuration);
    }

    void HandleMiracleTimer()
    {
        if (isMiracleActive && Time.time >= miracleEndTime)
        {
            DeactivateMiracle();
        }
    }

    void DeactivateMiracle()
    {
        isMiracleActive = false;

        // Restore original materials
        for (int i = 0; i < playerRenderers.Length; i++)
        {
            if (playerRenderers[i] != null && originalMaterials[i] != null)
                playerRenderers[i].material = originalMaterials[i];
        }

        if (miracleEffect)
            miracleEffect.Stop();

        if (miracleDeactivateSound)
            AudioSource.PlayClipAtPoint(miracleDeactivateSound, transform.position);

        UIManager.Instance?.ShowNotification("Milagre finalizado", 1f);
    }

    void HandleEnergyRegen()
    {
        if (currentEnergy >= maxEnergy) return;
        if (Time.time < lastEnergyUseTime + energyRegenDelay) return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + energyRegenRate * Time.deltaTime);
        UIManager.Instance?.UpdateEnergyUI(currentEnergy, maxEnergy);
    }

    public bool UseEnergy(float amount)
    {
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            lastEnergyUseTime = Time.time;
            UIManager.Instance?.UpdateEnergyUI(currentEnergy, maxEnergy);
            return true;
        }
        return false;
    }

    public void RestoreEnergy(float amount)
    {
        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        UIManager.Instance?.UpdateEnergyUI(currentEnergy, maxEnergy);
    }

    void HandleResurrectionInput()
    {
        if (health.IsDead && Input.GetKeyDown(KeyCode.R))
        {
            TryResurrect();
        }
    }

    void TryResurrect()
    {
        bool usedMiracle = false;
        
        // Try to use miracle first (free resurrection)
        if (isMiracleActive)
        {
            usedMiracle = true;
        }
        else if (blessings.SpendBlessings(resurrectionBlessingCost))
        {
            // Paid with blessings
        }
        else
        {
            UIManager.Instance?.ShowNotification($"Precisa de {resurrectionBlessingCost} bênçãos ou Milagre ativo para ressuscitar!", 3f);
            return;
        }

        PerformResurrection(usedMiracle);
    }

    void PerformResurrection(bool usedMiracle)
    {
        health.Resurrect(resurrectionHealthPercent, resurrectionInvincibilityTime);

        if (resurrectionEffect)
            resurrectionEffect.Play();

        if (resurrectionSound)
            AudioSource.PlayClipAtPoint(resurrectionSound, transform.position);

        string msg = usedMiracle ? "RESSUSCITADO PELO MILAGRE!" : $"RESSUSCITADO (-{resurrectionBlessingCost} bênçãos)";
        UIManager.Instance?.ShowNotification(msg, 3f);
    }

    public void OnTunicLevelChanged(int level)
    {
        // Energy capacity increases with tunic level
        maxEnergy = 100f + (level - 1) * 25f;
        currentEnergy = Mathf.Min(currentEnergy, maxEnergy);
    }

    public bool CanTakeDamage()
    {
        return !isMiracleActive && !health.IsInvincible;
    }
}