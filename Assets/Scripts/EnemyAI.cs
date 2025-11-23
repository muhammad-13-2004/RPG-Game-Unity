using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("AI Settings")]
    public float detectionRange = 5f;
    public float speed = 2f;
    
    [Header("Debug")]
    public bool showRanges = true;

    public Transform player;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator animator;

    void Start()
    {
        // FIXED: Capital "P" for Player tag
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log("EnemyAI: Player found!");  // Success message
        }
        else
        {
            Debug.LogError("EnemyAI: Player NOT found! Tag must be 'Player' (capital P).");
            enabled = false;
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        rb.gravityScale = 0;
        rb.drag = 8f;
    }

    void Update()
    {
        if (player == null) return;
        
        float distance = Vector2.Distance(transform.position, player.position);
        
        if (distance < detectionRange)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            movement = direction;

            animator.SetFloat("xInput", direction.x);
            animator.SetFloat("yInput", direction.y);
            animator.SetFloat("Speed", movement.magnitude);
        }
        else
        {
            movement = Vector2.zero;
            animator.SetFloat("Speed", 0);
        }
    }
    
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        if (showRanges)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            if (player != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, player.position);
            }
        }
    }
}