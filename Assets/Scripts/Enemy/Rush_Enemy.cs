using System.Collections;
using UnityEngine;

public class Rush_Enemy : MonoBehaviour
{
    [Header("Base Target")]
    [Tooltip("基地のTransform。未設定の場合はEnemyMoveが取得した基地を使用")]
    public Transform baseTarget;

    [Header("Rush Settings")]
    [Tooltip("この距離まで基地に近づくと突進する")]
    public float chargeStartDistance = 4f;

    [Tooltip("突進前のため時間")]
    public float chargeTime = 0.5f;

    [Tooltip("突進速度")]
    public float rushSpeed = 6f;

    [Tooltip("突進を続ける最大時間")]
    public float rushDuration = 1.5f;

    [Tooltip("次の突進までの待ち時間")]
    public float cooldown = 1f;

    private EnemyMove enemyMove;
    private Rigidbody2D rb;
    private EnemyHealth enemyHealth;
    private bool isBusy;
    private bool isDead;

    void Start()
    {
        enemyMove = GetComponent<EnemyMove>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (enemyMove == null)
        {
            Debug.LogError("Rush_Enemy requires EnemyMove!", this);
            enabled = false;
            return;
        }

        rb = enemyMove.GetRigidBody();
        if (rb == null)
        {
            Debug.LogError("Rush_Enemy requires Rigidbody2D!", this);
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
        if (isDead || isBusy || (enemyHealth != null && enemyHealth.IsDead))
            return;

        if (baseTarget == null)
            baseTarget = enemyMove.GetBaseTarget();

        if (baseTarget == null || !enemyMove.HasDetectedBase())
            return;

        float distance = Vector2.Distance(transform.position, baseTarget.position);
        if (distance <= chargeStartDistance)
            StartCoroutine(RushRoutine());
    }

    IEnumerator RushRoutine()
    {
        isBusy = true;
        enemyMove.canMove = false;
        rb.velocity = new Vector2(0f, rb.velocity.y);

        yield return new WaitForSeconds(chargeTime);

        if (isDead || (enemyHealth != null && enemyHealth.IsDead) || baseTarget == null)
        {
            FinishRush();
            yield break;
        }

        float timer = 0f;

        while (timer < rushDuration &&
               !isDead &&
               (enemyHealth == null || !enemyHealth.IsDead) &&
               baseTarget != null)
        {
            float direction = Mathf.Sign(baseTarget.position.x - transform.position.x);
            rb.velocity = new Vector2(direction * rushSpeed, rb.velocity.y);

            timer += Time.deltaTime;
            yield return null;
        }

        rb.velocity = new Vector2(0f, rb.velocity.y);
        enemyMove.canMove = true;

        yield return new WaitForSeconds(cooldown);

        FinishRush();
    }

    void FinishRush()
    {
        if (isDead)
            return;

        enemyMove.canMove = true;
        isBusy = false;
    }

    public void MarkDead()
    {
        isDead = true;
        StopAllCoroutines();

        if (enemyMove != null)
            enemyMove.canMove = false;

        if (rb != null)
            rb.velocity = Vector2.zero;
    }
}
