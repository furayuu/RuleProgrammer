
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 2f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Auto Jump")]
    public bool enableAutoJump = true;
    public float autoJumpForce = 7f;
    public float maxStepHeight = 1.1f;
    public float stepCheckDistance = 0.12f;
    public float autoJumpCooldown = 0.5f;

    [HideInInspector]
    public bool canMove = true;

    [HideInInspector]
    public bool autoMove = true;

    protected bool isGrounded;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D bodyCollider;

    private float jumpTimer;

    void Start()
    {
        GameObject playerObj =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        animator.SetBool("IsGrounded", isGrounded);

        if (jumpTimer > 0f)
        {
            jumpTimer -= Time.deltaTime;
        }

        // 自動的に一段高い地形をジャンプする
        CheckAutoJump();

        if (!canMove)
            return;

        if (autoMove)
        {
            MoveToPlayer();
        }
    }

    // 前方の地形を検出して自動ジャンプする
    void CheckAutoJump()
    {
        if (!enableAutoJump ||
            !isGrounded ||
            jumpTimer > 0f ||
            rb == null ||
            bodyCollider == null)
            return;

        // 現在の移動方向を取得する
        float direction = Mathf.Sign(rb.velocity.x);

        if (Mathf.Abs(rb.velocity.x) < 0.05f)
            return;

        // 現在の地面の高さを取得する
        float groundY =
            groundCheck.position.y - groundCheckRadius;

        // 敵の進行方向にある地面の位置を計算する
        float checkX =
            bodyCollider.bounds.center.x +
            direction * (
                bodyCollider.bounds.extents.x +
                stepCheckDistance
            );

        // 最大ジャンプ可能な高さから下方向に地面を探す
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

        // 前方の地面との高さの差を計算する
        float stepHeight = hit.point.y - groundY;

        // 一段以内の高低差がある場合にジャンプする
        if (stepHeight > 0.1f &&
            stepHeight <= maxStepHeight)
        {
            Jump();
        }
    }

    // 自動ジャンプを実行する
    void Jump()
    {
        rb.velocity = new Vector2(
            rb.velocity.x,
            autoJumpForce
        );

        jumpTimer = autoJumpCooldown;
    }

    void MoveToPlayer()
    {
        if (player == null)
            return;

        float direction =
            Mathf.Sign(player.position.x - transform.position.x);

        Move(direction);
    }

    public void Move(float direction)
    {
        rb.velocity = new Vector2(
            direction * moveSpeed,
            rb.velocity.y
        );

        if (direction != 0)
        {
            transform.localScale = new Vector3(
                direction > 0 ? 1 : -1,
                1,
                1
            );
        }

        animator.SetBool(
            "IsRunning",
            Mathf.Abs(direction) > 0.01f
        );
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    public Transform GetPlayer()
    {
        return player;
    }

    public Rigidbody2D GetRigidBody()
    {
        return rb;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = isGrounded ? Color.green : Color.red;

        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
