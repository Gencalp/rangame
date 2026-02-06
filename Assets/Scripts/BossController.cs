using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 20;
    public float chargeSpeed = 7f;
    public float chargeDuration = 1.5f;
    public float pauseBetweenPhases = 2f;
    public int contactDamage = 2;

    [Header("Add Spawning")]
    public GameObject addPrefab;
    public int addsPerWave = 2;
    public float addSpawnRadius = 3f;

    private int currentHealth;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isActive = true;

    private enum BossPhase { Idle, Charging, Spawning }
    private BossPhase currentPhase = BossPhase.Idle;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(BossLoop());
    }

    IEnumerator BossLoop()
    {
        yield return new WaitForSeconds(1f);

        while (isActive)
        {
            // Phase 1: Charge at closest player
            currentPhase = BossPhase.Charging;
            yield return StartCoroutine(ChargePhase());

            yield return new WaitForSeconds(pauseBetweenPhases);

            // Phase 2: Spawn adds
            currentPhase = BossPhase.Spawning;
            SpawnAdds();
            sr.color = Color.magenta;

            yield return new WaitForSeconds(pauseBetweenPhases);
            sr.color = new Color(0.5f, 0f, 0.5f); // Dark purple
        }
    }

    IEnumerator ChargePhase()
    {
        Transform target = FindClosestPlayer();
        if (target == null) yield break;

        // Telegraph: flash
        sr.color = Color.yellow;
        yield return new WaitForSeconds(0.5f);

        // Charge
        sr.color = Color.red;
        Vector2 dir = ((Vector2)target.position - (Vector2)transform.position).normalized;

        float timer = 0f;
        while (timer < chargeDuration)
        {
            rb.linearVelocity = dir * chargeSpeed;
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
        rb.linearVelocity = Vector2.zero;
        sr.color = new Color(0.5f, 0f, 0.5f);
    }

    void SpawnAdds()
    {
        if (addPrefab == null) return;
        for (int i = 0; i < addsPerWave; i++)
        {
            Vector2 offset = Random.insideUnitCircle * addSpawnRadius;
            Instantiate(addPrefab, (Vector2)transform.position + offset, Quaternion.identity);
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

    void OnCollisionStay2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null && !player.IsDowned)
        {
            player.TakeDamage(contactDamage);
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        StartCoroutine(FlashWhite());

        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Boss Can: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            isActive = false;
            StopAllCoroutines();
            rb.linearVelocity = Vector2.zero;

            if (GameManager.Instance != null)
                GameManager.Instance.OnBossDefeated();

            // Bonus: show upgrade
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Harika! +1 Can");

            // Give both players +1 max health
            if (GameManager.Instance != null)
            {
                GameManager.Instance.player1.AddMaxHealth(1);
                GameManager.Instance.player2.AddMaxHealth(1);
            }

            Destroy(gameObject, 0.5f);
        }
    }

    IEnumerator FlashWhite()
    {
        if (sr != null)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            sr.color = new Color(0.5f, 0f, 0.5f);
        }
    }
}
