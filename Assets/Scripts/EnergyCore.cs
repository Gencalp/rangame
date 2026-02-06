using UnityEngine;

public class EnergyCore : MonoBehaviour
{
    private bool collected = false;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = Color.yellow;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && !player.IsDowned)
        {
            collected = true;
            if (GameManager.Instance != null)
                GameManager.Instance.CollectCore();

            Destroy(gameObject);
        }
    }
}
