using UnityEngine;

public class GhostAI : MonoBehaviour
{
    [Header("References")]
    public Transform meshRoot;

    [Header("Player Detection")]
    public float sightRange = 12f;
    public float attackRange = 1.3f;

    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3.5f;
    public float rotationSpeed = 8f;

    float verticalVelocity = 0f;
    float ghostGravity = -20f;

    [Header("Attack")]
    public float timeBetweenAttacks = 1.0f;
    public int damage = 1;

    [Header("Patrol Path")]
    public Transform[] patrolPoints;

    CharacterController controller;
    Animator animator;
    Transform player;
    PlayerHealth playerHealth;

    int currentPatrolIndex = 0;
    float attackCooldown = 0f;
    bool isDead = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator   = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player       = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }

        if (meshRoot == null)
            meshRoot = transform;
    }

    void Update()
    {
        if (isDead) return;

        attackCooldown -= Time.deltaTime;

        // If player dies → ghost returns to patrol
        if (playerHealth != null && playerHealth.isDead)
        {
            Patrol();
            return;
        }

        bool sawPlayer = false;

        if (player != null)
        {
            Vector3 ghostPos = meshRoot.position; ghostPos.y = 0f;
            Vector3 playerPos = player.position;  playerPos.y = 0f;

            float dist = Vector3.Distance(ghostPos, playerPos);

            if (dist <= sightRange)
            {
                sawPlayer = true;

                if (dist <= attackRange)
                {
                    HandleAttack();
                    FaceTowards(player.position);
                    animator.SetBool("IsMoving", false);
                    return;
                }
                else
                {
                    MoveTowards(player.position, chaseSpeed);
                    return;
                }
            }
        }

        if (!sawPlayer)
        {
            Patrol();
        }
    }

    // ---------------- MOVEMENT ----------------
    void Patrol()
    {
        if (patrolPoints.Length == 0)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        Transform target = patrolPoints[currentPatrolIndex];
        MoveTowards(target.position, patrolSpeed);

        Vector3 ghostPos = meshRoot.position; ghostPos.y = 0f;
        Vector3 targetPos = target.position;  targetPos.y = 0f;

        float dist = Vector3.Distance(ghostPos, targetPos);
        if (dist < 0.6f)
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void MoveTowards(Vector3 targetPos, float speed)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        dir.Normalize();

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += ghostGravity * Time.deltaTime;

        Vector3 finalMove =
            (dir * speed) +
            Vector3.up * verticalVelocity;

        controller.Move(finalMove * Time.deltaTime);

        FaceDirection(dir);
        animator.SetBool("IsMoving", true);
    }

    void FaceTowards(Vector3 worldPos)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f) return;
        FaceDirection(dir.normalized);
    }

    void FaceDirection(Vector3 dir)
    {
        Quaternion targetRot = Quaternion.LookRotation(dir);
        meshRoot.rotation = Quaternion.Slerp(
            meshRoot.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }

    // ---------------- ATTACK ----------------
    void HandleAttack()
    {
        if (attackCooldown > 0f) return;

        attackCooldown = timeBetweenAttacks;
        animator.SetTrigger("Attack");

        if (AudioManager.Instance != null &&
            AudioManager.Instance.ghostAttack != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.ghostAttack);
        }
    }

    public void DealDamage()
    {
        if (isDead || playerHealth == null || playerHealth.isDead)
            return;

        Vector3 ghostPos = meshRoot.position; ghostPos.y = 0f;
        Vector3 playerPos = player.position;  playerPos.y = 0f;

        float dist = Vector3.Distance(ghostPos, playerPos);

        if (dist <= attackRange + 0.2f)
            playerHealth.TakeDamage(damage);
    }

    // ---------------- DEATH ----------------
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        animator.SetBool("IsMoving", false);
        animator.SetTrigger("Die");

        if (AudioManager.Instance != null &&
            AudioManager.Instance.ghostDeath != null)
        {
            AudioManager.Instance.Play(AudioManager.Instance.ghostDeath);
        }

        controller.enabled = false;
        GetComponent<Collider>().enabled = false;

        Destroy(gameObject, 2f);
    }
}