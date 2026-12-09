using UnityEngine;

public class ShootingEnemy : MonoBehaviour
{
    [Header("Base Target")]
    [Tooltip("基地のTransform。未設定の場合はEnemyMoveが取得した基地を使用")]
    public Transform baseTarget;
    public float baseShootRange = 6f;

    [Header("Player Detection")]
    public float playerAlertDistance = 6f;
    public float minDistance = 3f;
    public float maxDistance = 6f;
    public float returnDistanceMargin = 2f;

    [Header("Shoot")]
    public float attackRange = 8f;
    public float shotInterval = 1f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    [Header("Target Refresh")]
    public float targetRefreshTime = 0.2f;

    private EnemyMove enemyMove;
    private float shotTimer;
    private float targetTimer;
    private Transform attackTarget;
    private Transform playerTarget;
    private bool respondingToPlayer;

    void Start()
    {
        enemyMove = GetComponent<EnemyMove>();

        if (enemyMove == null)
        {
            Debug.LogError("ShootingEnemy requires EnemyMove!", this);
            enabled = false;
            return;
        }

        if (baseTarget == null)
        {
            BaseHealth baseHealth = FindObjectOfType<BaseHealth>();
            if (baseHealth != null)
                baseTarget = baseHealth.transform;
        }

        if (bulletPrefab == null)
            Debug.LogError("ShootingEnemy: Bullet Prefab is not assigned.", this);

        if (firePoint == null)
            Debug.LogError("ShootingEnemy: Fire Point is not assigned.", this);
    }

    void Update()
    {
        if (baseTarget == null)
            baseTarget = enemyMove.GetBaseTarget();

        UpdatePlayerMode();
        MoveControl();
        UpdateTarget();
        ShotControl();
    }

    void UpdatePlayerMode()
    {
        playerTarget = enemyMove.GetPlayer();

        if (playerTarget == null)
        {
            respondingToPlayer = false;
            return;
        }

        float playerDistance = Vector2.Distance(transform.position, playerTarget.position);

        if (!respondingToPlayer && playerDistance <= playerAlertDistance)
            respondingToPlayer = true;
        else if (respondingToPlayer &&
                 playerDistance > playerAlertDistance + returnDistanceMargin)
            respondingToPlayer = false;
    }

    void MoveControl()
    {
        if (respondingToPlayer && playerTarget != null)
        {
            float distance = Vector2.Distance(transform.position, playerTarget.position);
            float direction = Mathf.Sign(playerTarget.position.x - transform.position.x);

            if (distance < minDistance)
                enemyMove.SetMovementOverride(-direction);
            else if (distance > maxDistance)
                enemyMove.SetMovementOverride(direction);
            else
                enemyMove.SetMovementOverride(0f);

            return;
        }

        if (baseTarget != null &&
            enemyMove.HasDetectedBase() &&
            Vector2.Distance(transform.position, baseTarget.position) <= baseShootRange)
        {
            enemyMove.SetMovementOverride(0f);
        }
        else
        {
            enemyMove.ClearMovementOverride();
        }
    }

    void UpdateTarget()
    {
        targetTimer += Time.deltaTime;
        if (targetTimer < targetRefreshTime)
            return;

        targetTimer = 0f;

        Transform nearestTarget = GetNearestTarget();

        if (nearestTarget != null)
            attackTarget = nearestTarget;
        else if (baseTarget != null &&
                 enemyMove.HasDetectedBase() &&
                 Vector2.Distance(transform.position, baseTarget.position) <= baseShootRange)
            attackTarget = baseTarget;
        else
            attackTarget = null;
    }

    void ShotControl()
    {
        if (attackTarget == null || bulletPrefab == null || firePoint == null)
            return;

        shotTimer += Time.deltaTime;
        if (shotTimer >= shotInterval)
        {
            shotTimer = 0f;
            Shoot(attackTarget);
        }
    }

    void Shoot(Transform target)
    {
        if (target == null)
            return;

        Vector2 direction = ((Vector2)target.position - (Vector2)firePoint.position).normalized;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();

        if (enemyBullet != null)
            enemyBullet.SetDirection(direction);
        else
        {
            Debug.LogError("ShootingEnemy: Bullet Prefab requires EnemyBullet!", bullet);
            Destroy(bullet);
        }
    }

    Transform GetNearestTarget()
    {
        Transform nearest = null;
        float nearestDistance = attackRange;

        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");

        foreach (GameObject obj in players)
        {
            float distance = Vector2.Distance(transform.position, obj.transform.position);
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearest = obj.transform;
            }
        }

        foreach (GameObject obj in allies)
        {
            float distance = Vector2.Distance(transform.position, obj.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = obj.transform;
            }
        }

        return nearest;
    }
}
