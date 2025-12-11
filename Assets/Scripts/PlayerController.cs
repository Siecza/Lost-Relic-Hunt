using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float rotationSpeed = 180f;

    [Header("Jumping")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    private float verticalVelocity;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrainPerSecond = 20f;
    public float staminaRegenPerSecond = 15f;
    public Image staminaFill;

    [Header("Combat")]
    public float attackLockDuration = 0.4f;
    public int punchDamage = 1;
    public float punchRange = 1.2f;
    public float punchRadius = 0.7f;
    public LayerMask enemyLayer;

    [Header("Animation")]
    public Animator animator;

    private CharacterController controller;

    private float currentStamina;
    public bool isRunning;
    private float verticalInput;
    private bool grounded;
    private bool isJumping;

    private bool isAttacking;
    private float attackLockTimer;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        currentStamina = maxStamina;
    }

    private void Update()
    {
        if (PauseMenuUI.GameIsPaused)
        {
            if (AudioManager.Instance != null)
            {
                if (AudioManager.Instance.walking.isPlaying)
                    AudioManager.Instance.walking.Stop();

                if (AudioManager.Instance.running.isPlaying)
                    AudioManager.Instance.running.Stop();
            }
            return;
        }

        HandleAttackInput();
        HandleMovementAndRotation();
        HandleStamina();
        UpdateAnimator();
        HandleFootsteps();
        UpdateStaminaUI();
    }

    // ---------------- COMBAT ----------------
    private void HandleAttackInput()
    {
        if (isAttacking)
        {
            attackLockTimer -= Time.deltaTime;
            if (attackLockTimer <= 0f)
                isAttacking = false;

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            StartPunch();
            animator.SetTrigger("PunchLeft");
        }
        else if (Input.GetMouseButtonDown(1))
        {
            StartPunch();
            animator.SetTrigger("PunchRight");
        }
    }

    private void StartPunch()
    {
        isAttacking = true;
        attackLockTimer = attackLockDuration;

        // Play punch SFX
        if (AudioManager.Instance != null && AudioManager.Instance.punch != null)
        {
            AudioManager.Instance.punch.Play();
        }

        DoPunchDamage();
    }

    private void DoPunchDamage()
    {
        Vector3 origin = transform.position
                         + transform.forward * punchRange
                         + Vector3.up * 1.0f;

        Collider[] hits = Physics.OverlapSphere(origin, punchRadius, enemyLayer);

        foreach (Collider hit in hits)
        {
            GhostHealth gh = hit.GetComponentInParent<GhostHealth>();
            if (gh != null)
                gh.TakeDamage(punchDamage);
        }
    }

    // ---------------- MOVEMENT ----------------
    private void HandleMovementAndRotation()
    {
        float h = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (!isAttacking && Mathf.Abs(h) > 0.01f)
            transform.Rotate(0f, h * rotationSpeed * Time.deltaTime, 0f);

        Vector3 moveDir = Vector3.zero;
        if (!isAttacking)
            moveDir = transform.forward * Mathf.Clamp(verticalInput, -1f, 1f);

        grounded = controller.isGrounded;

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
            if (isJumping) isJumping = false;
        }

        bool jumpPressed = !isAttacking && grounded && Input.GetKeyDown(KeyCode.Space);
        if (jumpPressed)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            isJumping = true;
        }

        verticalVelocity += gravity * Time.deltaTime;

        bool wantsToRun = !isAttacking &&
                          Input.GetKey(KeyCode.LeftShift) &&
                          verticalInput > 0.1f;

        isRunning = wantsToRun && currentStamina > 0f;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        Vector3 velocity = moveDir * currentSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    // ---------------- STAMINA ----------------
    private void HandleStamina()
    {
        if (isRunning)
        {
            currentStamina -= staminaDrainPerSecond * Time.deltaTime;
            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isRunning = false;
            }
        }
        else
        {
            currentStamina += staminaRegenPerSecond * Time.deltaTime;
            if (currentStamina > maxStamina)
                currentStamina = maxStamina;
        }
    }

    // ---------------- ANIMATOR ----------------
    private void UpdateAnimator()
    {
        float speedParam = 0f;

        if (!isAttacking && Mathf.Abs(verticalInput) > 0.01f)
        {
            if (verticalInput > 0.1f)
                speedParam = isRunning ? 1f : 0.5f;
            else if (verticalInput < -0.1f)
                speedParam = -0.5f;
        }

        animator.SetFloat("Speed", speedParam);
        animator.SetBool("IsJumping", isJumping);
    }

    // ---------------- FOOTSTEPS ----------------
    private void HandleFootsteps()
    {
        if (AudioManager.Instance == null) return;

        bool isMoving = Mathf.Abs(verticalInput) > 0.1f && !isAttacking && !isJumping;

        if (isMoving)
        {
            if (isRunning)
            {
                // Running
                if (!AudioManager.Instance.running.isPlaying)
                {
                    AudioManager.Instance.walking.Stop();
                    AudioManager.Instance.running.loop = true;
                    AudioManager.Instance.running.Play();
                }
            }
            else
            {
                if (!AudioManager.Instance.walking.isPlaying)
                {
                    AudioManager.Instance.running.Stop();
                    AudioManager.Instance.walking.loop = true;
                    AudioManager.Instance.walking.Play();
                }
            }
        }
        else
        {
            if (AudioManager.Instance.walking.isPlaying)
                AudioManager.Instance.walking.Stop();

            if (AudioManager.Instance.running.isPlaying)
                AudioManager.Instance.running.Stop();
        }
    }

    // ---------------- UI ----------------
    private void UpdateStaminaUI()
    {
        if (staminaFill != null)
            staminaFill.fillAmount = currentStamina / maxStamina;
    }
}