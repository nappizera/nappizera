using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Type")]
    public EnemyType enemyType = EnemyType.Centurion;
    public bool isBoss = false;

    [Header("Detection")]
    public float detectionRange = 20f;
    public float attackRange = 2f;
    public float fieldOfView = 120f;
    public LayerMask playerLayer;
    public LayerMask obstacleLayer;

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 5f;
    public float stopDistance = 1.5f;

    [Header("Combat")]
    public float meleeDamage = 15f;
    public float meleeCooldown = 1.5f;
    public float projectileDamage = 10f;
    public float projectileSpeed = 20f;
    public float projectileCooldown = 3f;
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Special Abilities")]
    public bool canTeleport = false; // Satanic Mage
    public float teleportCooldown = 5f;
    public float teleportRange = 10f;
    public bool fearsPlayer = false; // Divine Crown effect

    [Header("Boss Settings")]
    public int bossPhase = 1;
    public float phase2HealthPercent = 0.5f;
    public float phase3HealthPercent = 0.25f;

    // Components
    private NavMeshAgent agent;
    private EnemyHealth health;
    private Transform player;
    private PlayerHealth playerHealth;
    private PlayerTunic playerTunic;
    private Animator animator;

    // State
    private enum AIState { Idle, Patrol, Chase, Attack, Flee, Teleporting }
    private AIState currentState = AIState.Idle;
    private float lastAttackTime;
    private float lastProjectileTime;
    private float lastTeleportTime;
    private Vector3 patrolTarget;
    private float patrolTimer;
    private bool hasSeenPlayer;
    private float loseSightTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        animator = GetComponentInChildren<Animator>();

        if (agent != null)
        {
            agent.speed = walkSpeed;
            agent.stoppingDistance = stopDistance;
        }
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
            playerTunic = player.GetComponent<PlayerTunic>();
        }

        // Initial patrol point
        FindPatrolPoint();
    }

    void Update()
    {
        if (health.IsDead) return;

        // Check for fear (Divine Crown)
        CheckFear();

        // State machine
        switch (currentState)
        {
            case AIState.Idle:
                UpdateIdle();
                break;
            case AIState.Patrol:
                UpdatePatrol();
                break;
            case AIState.Chase:
                UpdateChase();
                break;
            case AIState.Attack:
                UpdateAttack();
                break;
            case AIState.Flee:
                UpdateFlee();
                break;
            case AIState.Teleporting:
                UpdateTeleporting();
                break;
        }

        // Boss phase transitions
        if (isBoss)
        {
            CheckBossPhases();
        }

        // Animation
        UpdateAnimator();
    }

    void CheckFear()
    {
        if (!fearsPlayer) return;
        
        var accessory = AccessorySystem.Instance;
        if (accessory != null && (accessory.equippedHead?.accessoryName == "Coroa de Ouro Divina" || accessory.equippedBody?.accessoryName == "Coroa de Ouro Divina"))
        {
            float fearRange = 15f + (playerTunic?.CurrentLevel ?? 1) * 3f;
            float dist = Vector3.Distance(transform.position, player.position);
            
            if (dist < fearRange && currentState != AIState.Flee)
            {
                currentState = AIState.Flee;
            }
        }
    }

    void UpdateIdle()
    {
        if (CanSeePlayer())
        {
            currentState = AIState.Chase;
            hasSeenPlayer = true;
            return;
        }

        patrolTimer += Time.deltaTime;
        if (patrolTimer > 5f)
        {
            currentState = AIState.Patrol;
            patrolTimer = 0;
            FindPatrolPoint();
        }
    }

    void UpdatePatrol()
    {
        if (CanSeePlayer())
        {
            currentState = AIState.Chase;
            hasSeenPlayer = true;
            return;
        }

        if (agent != null && agent.remainingDistance < 1f)
        {
            currentState = AIState.Idle;
        }
    }

    void UpdateChase()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // Check if lost sight
        if (!CanSeePlayer())
        {
            loseSightTimer += Time.deltaTime;
            if (loseSightTimer > 3f)
            {
                currentState = AIState.Idle;
                hasSeenPlayer = false;
                loseSightTimer = 0;
                return;
            }
        }
        else
        {
            loseSightTimer = 0;
        }

        // Move to player
        if (agent != null)
        {
            agent.speed = runSpeed;
            agent.SetDestination(player.position);
        }

        // Check attack range
        if (dist <= attackRange)
        {
            currentState = AIState.Attack;
        }
    }

    void UpdateAttack()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // Face player
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotationSpeed * Time.deltaTime);
        }

        // Melee attack
        if (Time.time >= lastAttackTime + meleeCooldown && dist <= attackRange)
        {
            PerformMeleeAttack();
        }

        // Ranged attack (for soldiers, demons, mages)
        if (ShouldUseRanged() && Time.time >= lastProjectileTime + projectileCooldown && dist > attackRange && dist < 30f)
        {
            FireProjectile();
        }

        // Teleport (Satanic Mage)
        if (canTeleport && Time.time >= lastTeleportTime + teleportCooldown && dist < 15f && Random.value < 0.3f)
        {
            currentState = AIState.Teleporting;
        }

        // Exit attack state if player moves away
        if (dist > attackRange + 1f)
        {
            currentState = AIState.Chase;
        }
    }

    void UpdateFlee()
    {
        if (player == null) return;

        Vector3 fleeDirection = (transform.position - player.position).normalized;
        Vector3 fleeTarget = transform.position + fleeDirection * 15f;

        // Find valid NavMesh point
        NavMeshHit hit;
        if (NavMesh.SamplePosition(fleeTarget, out hit, 5f, NavMesh.AllAreas))
        {
            if (agent != null)
            {
                agent.speed = runSpeed * 1.5f;
                agent.SetDestination(hit.position);
            }
        }

        // Stop fleeing if far enough
        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > 25f)
        {
            currentState = AIState.Idle;
        }
    }

    void UpdateTeleporting()
    {
        // Teleport behind player
        Vector3 teleportPos = player.position - player.forward * 3f + new Vector3(Random.Range(-2f, 2f), 0, Random.Range(-2f, 2f));
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(teleportPos, out hit, 3f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            if (agent != null) agent.Warp(hit.position);
        }

        lastTeleportTime = Time.time;
        currentState = AIState.Chase;
    }

    void PerformMeleeAttack()
    {
        lastAttackTime = Time.time;

        if (animator) animator.SetTrigger("Attack");

        // Damage player
        if (playerHealth != null && !playerHealth.IsInvincible)
        {
            Vector3 knockback = (player.position - transform.position).normalized;
            playerHealth.TakeDamage(meleeDamage, knockback);
        }
    }

    bool ShouldUseRanged()
    {
        return enemyType == EnemyType.Demon || enemyType == EnemyType.Soldier || enemyType == EnemyType.SatanicMage;
    }

    void FireProjectile()
    {
        lastProjectileTime = Time.time;

        if (animator) animator.SetTrigger("Shoot");

        if (projectilePrefab && firePoint)
        {
            Vector3 direction = (player.position - firePoint.position).normalized;
            GameObject proj = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));
            var projectile = proj.GetComponent<EnemyProjectile>();
            if (projectile)
                projectile.Initialize(projectileDamage, projectileSpeed, direction, gameObject);
        }
    }

    bool CanSeePlayer()
    {
        if (player == null) return false;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return false;

        // Check FOV
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > fieldOfView / 2f) return false;

        // Check line of sight (raycast)
        Ray ray = new Ray(transform.position + Vector3.up, toPlayer);
        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, obstacleLayer | playerLayer))
        {
            return hit.collider.CompareTag("Player");
        }

        return false;
    }

    void FindPatrolPoint()
    {
        Vector3 randomDir = Random.insideUnitSphere * 15f;
        randomDir += transform.position;
        
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDir, out hit, 5f, NavMesh.AllAreas))
        {
            patrolTarget = hit.position;
            if (agent != null) agent.SetDestination(patrolTarget);
        }
    }

    void CheckBossPhases()
    {
        float healthPercent = health.HealthPercent;
        
        if (healthPercent <= phase3HealthPercent && bossPhase < 3)
        {
            bossPhase = 3;
            OnPhaseChange(3);
        }
        else if (healthPercent <= phase2HealthPercent && bossPhase < 2)
        {
            bossPhase = 2;
            OnPhaseChange(2);
        }
    }

    void OnPhaseChange(int phase)
    {
        Debug.Log($"{bossName} entrou na Fase {phase}!");
        
        // Increase stats per phase
        meleeDamage *= 1.3f;
        projectileDamage *= 1.3f;
        meleeCooldown *= 0.8f;
        projectileCooldown *= 0.8f;
        runSpeed *= 1.2f;
        
        if (agent) agent.speed = runSpeed;

        // Visual effect
        if (phase == 2)
        {
            // Red glow
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var r in renderers) r.material.color = Color.red;
        }
        else if (phase == 3)
        {
            // Intense red + particles
            var renderers = GetComponentsInChildren<Renderer>();
            foreach (var r in renderers) r.material.color = new Color(1f, 0f, 0f, 1f);
        }

        UIManager.Instance?.ShowNotification($"{bossName} - FASE {phase}!", 3f);
    }

    public void OnDamaged()
    {
        if (currentState == AIState.Idle || currentState == AIState.Patrol)
        {
            currentState = AIState.Chase;
            hasSeenPlayer = true;
        }
    }

    void UpdateAnimator()
    {
        if (animator == null) return;

        float speed = agent != null ? agent.velocity.magnitude : 0f;
        animator.SetFloat("Speed", speed);
        animator.SetBool("IsAttacking", currentState == AIState.Attack);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // FOV
        Vector3 left = Quaternion.Euler(0, -fieldOfView / 2, 0) * transform.forward * detectionRange;
        Vector3 right = Quaternion.Euler(0, fieldOfView / 2, 0) * transform.forward * detectionRange;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}