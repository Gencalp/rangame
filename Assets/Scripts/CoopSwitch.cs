using UnityEngine;

public class CoopSwitch : MonoBehaviour
{
    [Header("Settings")]
    public Gate linkedGate;
    public CoopSwitch pairedSwitch; // The other switch that must be pressed simultaneously
    public float holdTime = 2f;

    private bool isPressed = false;
    private float pressTimer = 0f;
    private SpriteRenderer sr;

    public bool IsPressed => isPressed;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = Color.gray;
    }

    void Update()
    {
        if (linkedGate != null && linkedGate.IsOpen) return;

        if (isPressed && pairedSwitch != null && pairedSwitch.IsPressed)
        {
            pressTimer += Time.deltaTime;
            if (sr != null) sr.color = Color.green;

            if (pressTimer >= holdTime)
            {
                if (linkedGate != null)
                    linkedGate.Open();
            }
        }
        else
        {
            pressTimer = 0f;
            if (sr != null)
                sr.color = isPressed ? Color.yellow : Color.gray;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            isPressed = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            isPressed = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null)
        {
            isPressed = false;
            pressTimer = 0f;
        }
    }
}
