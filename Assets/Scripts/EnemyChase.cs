using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Stats")]
    public float moveSpeed = 3f;
    public int maxHealth = 3;
    public int damage = 1;
    public float attackCooldown = 1f;

    private int currentHealth;
    private float attackTimer = 0f;
    private Transform target;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        FindClosestPlayer();
    }

    void Update()
    {
        FindClosestPlayer();
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector2 dir = ((Vector2)target.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }

    void FindClosestPlayer()
    {
        if (GameManager.Instance == null) return;

        PlayerController p1 = GameManager.Instance.player1;
        PlayerController p2 = GameManager.Instance.player2;

        float d1 = (p1 != null && !p1.IsDowned) ?
            Vector2.Distance(transform.position, p1.transform.position) : float.MaxValue;
        float d2 = (p2 != null && !p2.IsDowned) ?
            Vector2.Distance(transform.position, p2.transform.position) : float.MaxValue;

        if (d1 < d2 && p1 != null && !p1.IsDowned)
            target = p1.transform;
        else if (p2 != null && !p2.IsDowned)
            target = p2.transform;
        else
            target = null;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (attackTimer > 0f) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null && !player.IsDowned)
        {
            player.TakeDamage(damage);
            attackTimer = attackCooldown;
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        StartCoroutine(FlashRed());
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        if (sr != null)
        {
            Color orig = sr.color;
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            sr.color = orig;
        }
    }
}
