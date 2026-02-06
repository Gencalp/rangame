using UnityEngine;

public class Barrier : MonoBehaviour
{
    void Start()
    {
        // Set barrier visual
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = new Color(0f, 0.8f, 1f, 0.6f); // Translucent cyan
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Block enemies
        EnemyChase enemy = collision.gameObject.GetComponent<EnemyChase>();
        if (enemy != null)
        {
            Rigidbody2D enemyRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (enemyRb != null)
                enemyRb.linearVelocity = Vector2.zero;
        }
    }
}
