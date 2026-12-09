using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 2f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Boundary Check")]
    public LayerMask boundaryLayer;
    public float boundaryCheckDistance = 0.35f;
    public float obstacleCheckDistance = 0.35f;

    [Header("Base Detection")]
    public float baseDetectionRange = 6f;

    [Header("Auto Jump")]
    public bool enableAutoJump = true;
    public float autoJumpForce = 7f;
    public float maxStepHeight = 1.1f;
    public float stepCheckDistance = 0.12f;
    public float autoJumpCooldown = 0.5f;

    [HideInInspector] public bool canMove = true;
    [HideInInspector] public bool autoMove = true;

    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D bodyCollider;
    private Transform baseTarget;

    private bool isGrounded;
    private bool hasDetectedBase;
    private float patrolDirection;
    private float jumpTimer;

    private bool hasMovementOverride;
    private float movementOverride;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();

        BaseHealth baseHealth = FindObjectOfType<BaseHealth>();
        if (baseHealth != null)
            baseTarget = baseHealth.transform;

        patrolDirection = Random.value < 0.5f ? -1f : 1f;
    }

    void Update()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );
        }

        if (animator != null)
            animator.SetBool("IsGrounded", isGrounded);

        if (jumpTimer > 0f)
            jumpTimer -= Time.deltaTime;

        CheckAutoJump();

        if (!canMove || rb == null)
            return;

        CheckBaseDetection();

        float direction = GetMovementDirection();

        if (!hasDetectedBase && !hasMovementOverride)
        {
            bool shouldTurn = IsBoundaryAhead();

            // 空中では通常の障害物判定を行わない
            if (isGrounded && IsImpassableObstacleAhead())
            {
                shouldTurn = true;
            }

            if (shouldTurn)
            {
                patrolDirection *= -1f;
                direction = patrolDirection;
            }
        }

        ApplyMovement(direction);
    }

    void CheckBaseDetection()
    {
        if (hasDetectedBase || baseTarget == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            baseTarget.position
        );

        if (distance <= baseDetectionRange)
            hasDetectedBase = true;
    }

    bool IsBoundaryAhead()
    {
        if (bodyCollider == null || boundaryCheckDistance <= 0f)
            return false;

        Bounds bounds = bodyCollider.bounds;
        float direction = patrolDirection;

        Vector2 origin = new Vector2(
            bounds.center.x + direction * (bounds.extents.x + 0.02f),
            bounds.center.y
        );

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.right * direction,
            boundaryCheckDistance,
            boundaryLayer
        );

        return hit.collider != null;
    }

    bool IsImpassableObstacleAhead()
    {
        if (bodyCollider == null || obstacleCheckDistance <= 0f)
            return false;

        Bounds bounds = bodyCollider.bounds;
        float direction = patrolDirection;

        Vector2 origin = new Vector2(
            bounds.center.x + direction * (bounds.extents.x + 0.02f),
            bounds.min.y + maxStepHeight + 0.15f
        );

        RaycastHit2D hit = Physics2D.Raycast(
            origin,
            Vector2.right * direction,
            obstacleCheckDistance,
            groundLayer
        );

        return hit.collider != null;
    }

    void CheckAutoJump()
    {
        if (!enableAutoJump ||
            !isGrounded ||
            jumpTimer > 0f ||
            rb == null ||
            bodyCollider == null)
            return;

        float direction = Mathf.Sign(rb.velocity.x);

        if (Mathf.Abs(rb.velocity.x) < 0.05f)
            return;

        float groundY = groundCheck.position.y - groundCheckRadius;

        float checkX = bodyCollider.bounds.center.x +
            direction * (bodyCollider.bounds.extents.x + stepCheckDistance);

        Vector2 rayOrigin = new Vector2(
            checkX,
            groundY + maxStepHeight + 0.2f
        );

        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin,
            Vector2.down,
            maxStepHeight + 0.4f,
            groundLayer
        );

        if (!hit)
            return;

        float stepHeight = hit.point.y - groundY;

        if (stepHeight > 0.1f && stepHeight <= maxStepHeight)
            Jump();
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, autoJumpForce);
        jumpTimer = autoJumpCooldown;
    }

    float GetMovementDirection()
    {
        if (hasMovementOverride)
            return movementOverride;

        if (hasDetectedBase && baseTarget != null)
            return Mathf.Sign(baseTarget.position.x - transform.position.x);

        return patrolDirection;
    }

    void ApplyMovement(float direction)
    {
        rb.velocity = new Vector2(direction * moveSpeed, rb.velocity.y);

        if (Mathf.Abs(direction) > 0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (direction > 0f ? 1f : -1f);
            transform.localScale = scale;
        }

        if (animator != null)
            animator.SetBool("IsRunning", Mathf.Abs(direction) > 0.01f);
    }

    public void SetMovementOverride(float direction)
    {
        hasMovementOverride = true;
        movementOverride = Mathf.Clamp(direction, -1f, 1f);
    }

    public void ClearMovementOverride()
    {
        hasMovementOverride = false;
    }

    // 既存スクリプトとの互換性を保つ
    public void Move(float direction)
    {
        SetMovementOverride(direction);
    }

    public bool HasDetectedBase()
    {
        return hasDetectedBase;
    }

    public Transform GetBaseTarget()
    {
        return baseTarget;
    }

    public float GetMovementDirectionValue()
    {
        return GetMovementDirection();
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public Transform GetPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        return playerObj != null ? playerObj.transform : null;
    }

    public Rigidbody2D GetRigidBody()
    {
        return rb;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, baseDetectionRange);
    }
}
