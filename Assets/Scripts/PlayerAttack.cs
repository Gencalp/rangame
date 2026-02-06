using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public int attackDamage = 1;
    public float attackCooldown = 0.4f;
    public LayerMask enemyLayer;

    private float attackTimer = 0f;
    private PlayerController playerController;

    void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (playerController.IsDowned || playerController.IsKO) return;

        attackTimer -= Time.deltaTime;

        bool attackPressed = false;
        if (playerController.playerIndex == 0)
        {
            // Player 1: LeftShift to attack
            attackPressed = Input.GetKeyDown(KeyCode.LeftShift);
        }
        else
        {
            // Player 2: Numpad0 or RightAlt to attack
            attackPressed = Input.GetKeyDown(KeyCode.Keypad0) || Input.GetKeyDown(KeyCode.RightAlt);
        }

        if (attackPressed && attackTimer <= 0f)
        {
            Attack();
            attackTimer = attackCooldown;
        }
    }

    void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        foreach (Collider2D hit in hits)
        {
            EnemyChase enemy = hit.GetComponent<EnemyChase>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
                continue;
            }

            TurretEnemy turret = hit.GetComponent<TurretEnemy>();
            if (turret != null)
            {
                turret.TakeDamage(attackDamage);
                continue;
            }

            BossController boss = hit.GetComponent<BossController>();
            if (boss != null)
            {
                boss.TakeDamage(attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
