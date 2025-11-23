using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackCooldown = 0.3f;
    
    [Header("Debug (Optional)")]
    public bool showDebugLogs = false;

    private Animator animator;
    private Rigidbody2D rb;
    private float attackTimer;
    
    // Store last non-zero movement direction for attack facing
    private Vector2 lastMovementDirection = Vector2.down;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Countdown timer
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;

        // Get movement input from your movement script (assuming it sets these in Animator)
        float xInput = animator.GetFloat("xInput");
        float yInput = animator.GetFloat("yInput");
        Vector2 currentInput = new Vector2(xInput, yInput);

        // Update last direction only when moving
        if (currentInput.sqrMagnitude > 0.01f)
        {
            lastMovementDirection = currentInput.normalized;
        }

        // Trigger attack
        if (Input.GetMouseButtonDown(0) && attackTimer <= 0 && !animator.GetBool("isAttacking"))
        {
            StartAttack();
        }
    }

    private void StartAttack()
    {
        if (showDebugLogs) Debug.Log("Attack Started!");

        // Set attack state
        animator.SetBool("isAttacking", true);

        // Pass attack direction to Animator (for 4-directional attack animations)
        animator.SetFloat("attackX", lastMovementDirection.x);
        animator.SetFloat("attackY", lastMovementDirection.y);

        rb.velocity = Vector2.zero;

        // Reset cooldown
        attackTimer = attackCooldown;
    }

    // Call this from Animation Event (at the end of attack animation clip)
    public void ResetAttack()
    {
        animator.SetBool("isAttacking", false);
        if (showDebugLogs) Debug.Log("Attack Finished!");
    }

    // Optional: Visual debug in Scene view
    private void OnDrawGizmosSelected()
    {
        if (animator != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, lastMovementDirection * 1.5f);
        }
    }
}