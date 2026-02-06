using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;
    public float smoothSpeed = 5f;
    public float minSize = 5f;
    public float maxSize = 12f;
    public float sizeMultiplier = 0.6f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player1 == null || player2 == null) return;

        // Center between both players
        Vector3 midpoint = (player1.position + player2.position) / 2f;
        Vector3 targetPos = new Vector3(midpoint.x, midpoint.y, -10f);
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

        // Adjust camera size based on distance
        float dist = Vector2.Distance(player1.position, player2.position);
        float targetSize = Mathf.Clamp(dist * sizeMultiplier, minSize, maxSize);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, smoothSpeed * Time.deltaTime);
    }
}
