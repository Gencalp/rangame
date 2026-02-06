using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Identity")]
    public int playerIndex = 0; // 0 = Player1 (Mühendis), 1 = Player2 (Koşucu)
    public string playerName = "Oyuncu";

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Health")]
    public int maxHealth = 5;
    private int currentHealth;

    [Header("Downed State")]
    private bool isDowned = false;
    private float downedTimer = 0f;
    private float maxDownedTime = 10f;
    public bool IsDowned => isDowned;
    public bool IsKO { get; private set; } = false;

    [Header("Revive")]
    private bool isBeingRevived = false;
    private float reviveProgress = 0f;
    private float reviveTime = 2f;

    [Header("Ability Cooldowns")]
    public float abilityCooldown = 8f; // Barrier for P1, Dash for P2
    private float abilityCooldownTimer = 0f;
    public bool AbilityReady => abilityCooldownTimer <= 0f;

    [Header("Carrying")]
    public bool isCarryingCore = false;
    public float coreCarrySpeedMultiplier = 1f; // P2 carries faster

    [Header("Dash (Player 2)")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    private bool isDashing = false;
    public bool IsDashing => isDashing;

    [Header("Barrier (Player 1)")]
    public GameObject barrierPrefab;
    public float barrierDuration = 3f;

    [Header("References")]
    public SpriteRenderer spriteRenderer;
    public Color normalColor = Color.blue;
    public Color downedColor = Color.gray;
    public Color dashColor = Color.cyan;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = normalColor;

        // P2 carries cores faster
        if (playerIndex == 1)
            coreCarrySpeedMultiplier = 1.5f;
    }

    void Update()
    {
        if (IsKO || isDowned)
        {
            rb.linearVelocity = Vector2.zero;
            if (isDowned)
            {
                downedTimer += Time.deltaTime;
                if (downedTimer >= maxDownedTime)
                {
                    IsKO = true;
                    isDowned = false;
                }
            }
            return;
        }

        HandleInput();
        HandleAbilityCooldown();
    }

    void FixedUpdate()
    {
        if (IsKO || isDowned || isDashing) return;

        float speed = isCarryingCore ? moveSpeed * coreCarrySpeedMultiplier : moveSpeed;
        rb.linearVelocity = moveInput * speed;
    }

    void HandleInput()
    {
        if (playerIndex == 0)
        {
            // Player 1: WASD
            float h = 0f, v = 0f;
            if (Input.GetKey(KeyCode.A)) h = -1f;
            if (Input.GetKey(KeyCode.D)) h = 1f;
            if (Input.GetKey(KeyCode.W)) v = 1f;
            if (Input.GetKey(KeyCode.S)) v = -1f;
            moveInput = new Vector2(h, v).normalized;

            // Space = Barrier ability
            if (Input.GetKeyDown(KeyCode.Space) && AbilityReady)
                UseAbility();

            // E = Interact
            if (Input.GetKey(KeyCode.E))
                TryInteract();
        }
        else
        {
            // Player 2: Arrow keys
            float h = 0f, v = 0f;
            if (Input.GetKey(KeyCode.LeftArrow)) h = -1f;
            if (Input.GetKey(KeyCode.RightArrow)) h = 1f;
            if (Input.GetKey(KeyCode.UpArrow)) v = 1f;
            if (Input.GetKey(KeyCode.DownArrow)) v = -1f;
            moveInput = new Vector2(h, v).normalized;

            // RightCtrl = Dash ability
            if (Input.GetKeyDown(KeyCode.RightControl) && AbilityReady)
                UseAbility();

            // RightShift = Interact
            if (Input.GetKey(KeyCode.RightShift))
                TryInteract();

            // Enter = alternate dash key
            if (Input.GetKeyDown(KeyCode.Return) && AbilityReady)
                UseAbility();
        }
    }

    void HandleAbilityCooldown()
    {
        if (abilityCooldownTimer > 0f)
            abilityCooldownTimer -= Time.deltaTime;
    }

    void UseAbility()
    {
        if (playerIndex == 0)
        {
            // Mühendis: Place Barrier
            PlaceBarrier();
            abilityCooldownTimer = 8f;
        }
        else
        {
            // Koşucu: Dash
            StartCoroutine(DashCoroutine());
            abilityCooldownTimer = 3f;
        }
    }

    void PlaceBarrier()
    {
        if (barrierPrefab == null) return;
        Vector2 spawnPos = (Vector2)transform.position + moveInput.normalized * 1.5f;
        if (moveInput.magnitude < 0.1f)
            spawnPos = (Vector2)transform.position + Vector2.up * 1.5f;

        GameObject barrier = Instantiate(barrierPrefab, spawnPos, Quaternion.identity);
        Destroy(barrier, barrierDuration);
    }

    IEnumerator DashCoroutine()
    {
        isDashing = true;
        spriteRenderer.color = dashColor;
        Vector2 dashDir = moveInput.normalized;
        if (dashDir.magnitude < 0.1f) dashDir = Vector2.right;

        float timer = 0f;
        while (timer < dashDuration)
        {
            rb.linearVelocity = dashDir * dashSpeed;
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        isDashing = false;
        spriteRenderer.color = normalColor;
    }

    void TryInteract()
    {
        // Find nearby downed player to revive
        PlayerController otherPlayer = (playerIndex == 0) ?
            GameManager.Instance.player2 : GameManager.Instance.player1;

        if (otherPlayer != null && otherPlayer.isDowned && !otherPlayer.IsKO)
        {
            float dist = Vector2.Distance(transform.position, otherPlayer.transform.position);
            if (dist < 2f)
            {
                otherPlayer.ReceiveRevive(Time.deltaTime);
            }
        }
    }

    public void ReceiveRevive(float dt)
    {
        if (!isDowned) return;
        isBeingRevived = true;
        reviveProgress += dt;
        if (reviveProgress >= reviveTime)
        {
            Revive();
        }
    }

    void Revive()
    {
        isDowned = false;
        isBeingRevived = false;
        reviveProgress = 0f;
        downedTimer = 0f;
        currentHealth = maxHealth / 2 + 1;
        spriteRenderer.color = normalColor;
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateHealth(playerIndex, currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (isDowned || IsKO || isDashing) return;

        currentHealth -= damage;
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateHealth(playerIndex, currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            GoDown();
        }
        else
        {
            StartCoroutine(DamageFlash());
        }
    }

    IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.15f);
        spriteRenderer.color = normalColor;
    }

    void GoDown()
    {
        isDowned = true;
        downedTimer = 0f;
        reviveProgress = 0f;
        spriteRenderer.color = downedColor;
        rb.linearVelocity = Vector2.zero;
    }

    public void AddMaxHealth(int amount)
    {
        maxHealth += amount;
        currentHealth = maxHealth;
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateHealth(playerIndex, currentHealth, maxHealth);
    }
}
