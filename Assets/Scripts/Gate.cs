using UnityEngine;

public class Gate : MonoBehaviour
{
    private bool isOpen = false;
    public bool IsOpen => isOpen;

    private SpriteRenderer sr;
    private Collider2D col;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (sr != null)
            sr.color = new Color(0.6f, 0.3f, 0f); // Brown for closed gate
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

        if (sr != null)
            sr.color = new Color(0.6f, 0.3f, 0f, 0.3f); // Semi-transparent

        if (col != null)
            col.enabled = false;

        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("Kapı açıldı!");
    }
}
