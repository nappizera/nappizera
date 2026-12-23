using UnityEngine;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour
{
    [Header("Melee Attack")]
    public float punchDamage = 25f;
    public float kickDamage = 35f;
    public float meleeRange = 2f;
    public float meleeCooldown = 0.5f;
    public LayerMask enemyLayer;
    public Transform attackPoint;
    public float attackRadius = 0.5f;

    [Header("Energy Blast")]
    public GameObject energyBlastPrefab;
    public Transform blastSpawnPoint;
    public float blastDamage = 50f;
    public float blastSpeed = 30f;
    public float blastCooldown = 1f;
    public float blastEnergyCost = 15f;

    [Header("Telekinesis")]
    public float telekinesisRange = 15f;
    public float telekinesisForce = 20f;
    public float telekinesisHoldForce = 30f;
    public float telekinesisEnergyCost = 5f; // per second
    public LayerMask telekinesisLayer;

    [Header("Weapons")]
    public Transform weaponHoldPoint;
    public Weapon currentWeapon;
    public List<Weapon> ownedWeapons = new List<Weapon>();

    // Components
    private PlayerController controller;
    private PlayerMiracles miracles;
    private PlayerTunic tunic;
    private BlessingSystem blessings;
    private Animator animator;

    // State
    private float lastMeleeTime;
    private float lastBlastTime;
    private bool isPunchTurn = true;
    private GameObject telekinesisTarget;
    private Rigidbody telekinesisRigidbody;
    private Vector3 telekinesisOffset;

    public bool IsAttacking { get; private set; }
    public bool IsUsingTelekinesis => telekinesisTarget != null;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        miracles = GetComponent<PlayerMiracles>();
        tunic = GetComponent<PlayerTunic>();
        blessings = BlessingSystem.Instance;
        animator = GetComponentInChildren<Animator>();

        if (attackPoint == null)
            attackPoint = transform;

        // Start with fists
        EquipWeapon(null);
    }

    void Update()
    {
        HandleMeleeInput();
        HandleEnergyBlastInput();
        HandleTelekinesisInput();
        HandleWeaponInput();
        UpdateTelekinesis();
    }

    void HandleMeleeInput()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= lastMeleeTime + meleeCooldown && !IsUsingTelekinesis)
        {
            PerformMeleeAttack();
        }
    }

    void PerformMeleeAttack()
    {
        IsAttacking = true;
        lastMeleeTime = Time.time;

        float damage = isPunchTurn ? punchDamage : kickDamage;
        string trigger = isPunchTurn ? "Punch" : "Kick";
        
        if (animator) animator.SetTrigger(trigger);

        // Raycast/spherecast for hits
        Collider[] hits = Physics.OverlapSphere(attackPoint.position, attackRadius, enemyLayer);
        foreach (var hit in hits)
        {
            var enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, transform.forward);
                
                // Bonus blessings for melee kills
                if (enemy.IsDead)
                    blessings.AddBlessings(2);
            }
        }

        isPunchTurn = !isPunchTurn;
        Invoke(nameof(ResetAttack), 0.3f);
    }

    void ResetAttack()
    {
        IsAttacking = false;
    }

    void HandleEnergyBlastInput()
    {
        if (Input.GetMouseButtonDown(1) && Time.time >= lastBlastTime + blastCooldown && !IsUsingTelekinesis)
        {
            if (miracles.UseEnergy(blastEnergyCost))
            {
                FireEnergyBlast();
            }
        }
    }

    void FireEnergyBlast()
    {
        lastBlastTime = Time.time;
        
        if (animator) animator.SetTrigger("Blast");

        if (energyBlastPrefab && blastSpawnPoint)
        {
            GameObject blast = Instantiate(energyBlastPrefab, blastSpawnPoint.position, blastSpawnPoint.rotation);
            var blastScript = blast.GetComponent<EnergyBlast>();
            if (blastScript)
            {
                blastScript.Initialize(blastDamage, blastSpeed, transform.forward);
            }
        }
    }

    void HandleTelekinesisInput()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            if (telekinesisTarget == null)
            {
                TryGrabTarget();
            }
            else
            {
                HoldTarget();
            }
        }
        else if (telekinesisTarget != null)
        {
            ReleaseTarget();
        }
    }

    void TryGrabTarget()
    {
        if (!miracles.UseEnergy(telekinesisEnergyCost * Time.deltaTime)) return;

        Ray ray = new Ray(controller.cameraTransform.position, controller.cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, telekinesisRange, telekinesisLayer))
        {
            var rb = hit.rigidbody;
            var enemy = hit.collider.GetComponent<EnemyHealth>();
            
            if (rb != null && (enemy != null || hit.collider.CompareTag("Movable")))
            {
                telekinesisTarget = hit.collider.gameObject;
                telekinesisRigidbody = rb;
                telekinesisOffset = telekinesisTarget.transform.position - GetTelekinesisHoldPosition();
                telekinesisRigidbody.useGravity = false;
                telekinesisRigidbody.linearDamping = 5f;
                
                if (enemy != null)
                    enemy.SetTelekinesis(true);
            }
        }
    }

    Vector3 GetTelekinesisHoldPosition()
    {
        return controller.cameraTransform.position + controller.cameraTransform.forward * 5f;
    }

    void HoldTarget()
    {
        if (!miracles.UseEnergy(telekinesisEnergyCost * Time.deltaTime))
        {
            ReleaseTarget();
            return;
        }

        Vector3 targetPos = GetTelekinesisHoldPosition() + telekinesisOffset;
        Vector3 direction = (targetPos - telekinesisTarget.transform.position).normalized;
        float distance = Vector3.Distance(telekinesisTarget.transform.position, targetPos);
        
        telekinesisRigidbody.linearVelocity = direction * Mathf.Min(telekinesisHoldForce * distance, 50f);
    }

    void ReleaseTarget()
    {
        if (telekinesisRigidbody != null)
        {
            telekinesisRigidbody.useGravity = true;
            telekinesisRigidbody.linearDamping = 0f;
            
            var enemy = telekinesisTarget.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.SetTelekinesis(false);
        }
        
        telekinesisTarget = null;
        telekinesisRigidbody = null;
    }

    void UpdateTelekinesis()
    {
        // Visual feedback for telekinesis target
        if (telekinesisTarget != null)
        {
            var outline = telekinesisTarget.GetComponent<Outline>();
            if (outline == null)
                outline = telekinesisTarget.AddComponent<Outline>();
            outline.OutlineColor = Color.cyan;
            outline.OutlineWidth = 3f;
        }
    }

    void HandleWeaponInput()
    {
        if (currentWeapon == null) return;

        // Fire weapon
        if (Input.GetMouseButton(0) && currentWeapon.CanFire())
        {
            currentWeapon.Fire(controller.cameraTransform.position, controller.cameraTransform.forward);
        }

        // Reload
        if (Input.GetKeyDown(KeyCode.R) && currentWeapon.NeedsReload())
        {
            currentWeapon.Reload();
        }

        // Switch weapons
        for (int i = 0; i < ownedWeapons.Count; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                EquipWeapon(ownedWeapons[i]);
            }
        }
    }

    public void EquipWeapon(Weapon weapon)
    {
        currentWeapon = weapon;
        
        // Hide/show weapon model at hold point
        foreach (Transform child in weaponHoldPoint)
            Destroy(child.gameObject);
        
        if (weapon != null && weapon.weaponModel != null)
        {
            Instantiate(weapon.weaponModel, weaponHoldPoint);
        }
    }

    public void AddWeapon(Weapon weapon)
    {
        if (!ownedWeapons.Contains(weapon))
        {
            ownedWeapons.Add(weapon);
            if (currentWeapon == null)
                EquipWeapon(weapon);
        }
    }

    public float GetMeleeDamageMultiplier()
    {
        return tunic.GetDamageMultiplier();
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }
}