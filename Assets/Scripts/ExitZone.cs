using UnityEngine;

/// <summary>
/// Attach to the exit zone trigger. Detects when both players are inside.
/// </summary>
public class ExitZone : MonoBehaviour
{
    private bool player1Inside = false;
    private bool player2Inside = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null) return;

        if (pc.playerIndex == 0) player1Inside = true;
        if (pc.playerIndex == 1) player2Inside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null) return;

        if (pc.playerIndex == 0) player1Inside = false;
        if (pc.playerIndex == 1) player2Inside = false;
    }

    public bool BothPlayersInside => player1Inside && player2Inside;
}
