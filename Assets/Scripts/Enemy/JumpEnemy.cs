using UnityEngine;

public class JumpEnemy : MonoBehaviour
{
    [Header("Jump Settings")]
    [Tooltip("ジャンプ力")]
    public float jumpForce = 7f;

    [Tooltip("ジャンプ後、次のジャンプまでの待ち時間")]
    public float jumpCooldown = 0.5f;

    [Header("Base Target")]
    [Tooltip("既存Prefabとの互換性用。未設定でもEnemyMoveが基地を取得します")]
    public Transform baseTarget;

    private Rigidbody2D rb;
    private EnemyMove enemyMove;
    private EnemyHealth enemyHealth;
    private float jumpTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMove = GetComponent<EnemyMove>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (rb == null || enemyMove == null)
        {
            Debug.LogError("JumpEnemy requires Rigidbody2D and EnemyMove!", this);
            enabled = false;
            return;
        }

        if (baseTarget == null)
        {
            BaseHealth baseHealth = FindObjectOfType<BaseHealth>();
            if (baseHealth != null)
                baseTarget = baseHealth.transform;
        }
    }

    void Update()
    {
        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        if (jumpTimer > 0f)
            jumpTimer -= Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        if (!other.CompareTag("JumpTrigger") || jumpTimer > 0f)
            return;

        JumpTrigger trigger = other.GetComponent<JumpTrigger>();
        if (trigger == null)
            return;

        bool facingRight = transform.localScale.x > 0f;

        if (trigger.jumpDirection == JumpTrigger.JumpDirection.Right && !facingRight)
            return;

        if (trigger.jumpDirection == JumpTrigger.JumpDirection.Left && facingRight)
            return;

        if (!enemyMove.IsGrounded())
            return;

        Jump();
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpTimer = jumpCooldown;
    }
}
