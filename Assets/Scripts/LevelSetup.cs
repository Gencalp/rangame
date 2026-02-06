using UnityEngine;

public class LevelSetup : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject wallPrefab;
    public GameObject player1Prefab;
    public GameObject player2Prefab;
    public GameObject enemyChasePrefab;
    public GameObject turretPrefab;
    public GameObject energyCorePrefab;
    public GameObject switchPrefab;
    public GameObject gatePrefab;

    [Header("Spawn Points")]
    public Transform player1Spawn;
    public Transform player2Spawn;

    void Awake()
    {
        // This script helps coordinate level layout.
        // In practice, you place objects manually in the scene editor.
        // This is provided as a reference for programmatic level setup.
    }

    /// <summary>
    /// Creates a rectangular wall boundary around the play area.
    /// Call from inspector or another script if you want procedural walls.
    /// </summary>
    public void CreateBoundaryWalls(float width, float height)
    {
        if (wallPrefab == null) return;

        // Top wall
        CreateWall(new Vector2(0, height / 2), new Vector2(width + 1, 1));
        // Bottom wall
        CreateWall(new Vector2(0, -height / 2), new Vector2(width + 1, 1));
        // Left wall
        CreateWall(new Vector2(-width / 2, 0), new Vector2(1, height + 1));
        // Right wall
        CreateWall(new Vector2(width / 2, 0), new Vector2(1, height + 1));
    }

    void CreateWall(Vector2 position, Vector2 size)
    {
        GameObject wall = Instantiate(wallPrefab, position, Quaternion.identity, transform);
        wall.transform.localScale = new Vector3(size.x, size.y, 1f);
        wall.tag = "Wall";
    }
}
