using UnityEngine;

public class TurretEnemy : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 4;
    public float fireRate = 2f;
    public float range = 8f;
    public GameObject projectilePrefab;
    public float projectileSpeed = 4f;
    public int projectileDamage = 1;

    private int currentHealth;
    private float fireTimer;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        fireTimer = fireRate;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            TryShoot();
            fireTimer = fireRate;
        }
    }

    void TryShoot()
    {
        Transform target = FindClosestPlayer();
        if (target == null) return;

        float dist = Vector2.Distance(transform.position, target.position);
        if (dist > range) return;

        if (projectilePrefab == null) return;

        Vector2 dir = ((Vector2)target.position - (Vector2)transform.position).normalized;
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
        {
            p.Setup(dir, projectileSpeed, projectileDamage);
        }
    }

    Transform FindClosestPlayer()
    {
        if (GameManager.Instance == null) return null;

        PlayerController p1 = GameManager.Instance.player1;
        PlayerController p2 = GameManager.Instance.player2;

        float d1 = (p1 != null && !p1.IsDowned) ?
            Vector2.Distance(transform.position, p1.transform.position) : float.MaxValue;
        float d2 = (p2 != null && !p2.IsDowned) ?
            Vector2.Distance(transform.position, p2.transform.position) : float.MaxValue;

        if (d1 < d2 && p1 != null) return p1.transform;
        if (p2 != null) return p2.transform;
        return null;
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
