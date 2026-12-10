using UnityEngine;

[RequireComponent(typeof(DroneMovement1))]
public class SpawnerDeploy : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawnerPrefab;   // drag the EnemySpawner prefab (from Project window)

    [Header("Placement")]
    [Tooltip("Optional. If set, the spawner appears exactly here (e.g. an empty object you placed in the level).")]
    [SerializeField] private Transform spawnPoint;

    [Tooltip("Used when Spawn Point is empty: offset from the drone's START position.")]
    [SerializeField] private Vector2 offsetFromDrone = new Vector2(2.5f, 0f);

    [Tooltip("Put the spawner on the side the player is on.")]
    [SerializeField] private bool spawnTowardPlayer = true;

    [Header("Ground Snap")]
    [SerializeField] private bool snapToGround = true;
    [SerializeField] private LayerMask groundLayers;     // set this to your ground/platform layer
    [SerializeField] private float maxDropDistance = 20f;
    [SerializeField] private float heightAboveGround = 0f; // tweak so the sprite's feet sit on the floor
    [SerializeField, Range(0f, 1f)] private float minUpNormal = 0.7f; // rejects walls/steep slopes



    [Header("Other")]
    [SerializeField] private bool redeployIfDestroyed = false;

    private DroneMovement1 drone;
    private EnemySpawner spawnerInstance;
    private Vector2 startPos;
    private bool deployed;

    void Awake()
    {
        drone = GetComponent<DroneMovement1>();
        startPos = transform.position;   // the drone bobs and chases, so remember where it was placed
    }

    void OnEnable() => drone.PlayerSpotted += OnSpotted;
    void OnDisable() => drone.PlayerSpotted -= OnSpotted;

    void OnSpotted(Transform player)
    {
        if (spawnerPrefab == null) { Debug.LogError("SpawnerDeployer: spawner prefab not assigned", this); return; }
        if (spawnerInstance != null) return;
        if (deployed && !redeployIfDestroyed) return;

        if (!TryGetSpawnPosition(player, out Vector2 pos, out float groundY))
        {
            Debug.LogWarning("SpawnerDeploy: no ground found, spawner not deployed", this);
            return;   // never spawn in the air
        }

        spawnerInstance = Instantiate(spawnerPrefab, pos, Quaternion.identity);
        if (snapToGround) PlaceBottomOnGround(spawnerInstance.transform, groundY);
        spawnerInstance.Init(drone, player);
        deployed = true;
    }

    bool TryGetSpawnPosition(Transform player, out Vector2 pos, out float groundY)
    {
        groundY = 0f;

        // 1) Explicit spawn point (still snapped to ground)
        if (spawnPoint != null)
        {
            pos = spawnPoint.position;
            return !snapToGround || FindGround(pos, out groundY);
        }

        // 2) Offset from start position: try the preferred side first, then the other side
        float side = 1f;
        if (spawnTowardPlayer && player != null)
            side = Mathf.Sign(player.position.x - startPos.x);

        float[] sides = { side, -side };
        foreach (float s in sides)
        {
            pos = startPos + new Vector2(Mathf.Abs(offsetFromDrone.x) * s, offsetFromDrone.y);
            if (!snapToGround) return true;
            if (FindGround(pos, out groundY)) { pos.y = groundY; return true; }
        }

        pos = Vector2.zero;
        return false;
    }

    bool FindGround(Vector2 from, out float groundY)
    {
        groundY = 0f;

        var filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayers);
        filter.useTriggers = false;                 // ignore trigger boxes

        var hits = new RaycastHit2D[1];
        if (Physics2D.Raycast(from, Vector2.down, filter, hits, maxDropDistance) == 0)
            return false;                           // nothing below → pit / off the level

        RaycastHit2D hit = hits[0];
        if (hit.distance <= 0f) return false;       // ray started inside a wall/ground
        if (hit.normal.y < minUpNormal) return false; // hit a wall or steep slope, not a floor

        groundY = hit.point.y;
        return true;
    }

    Vector3 GetSpawnPosition(Transform player)
    {
        if (spawnPoint != null) return spawnPoint.position;

        Vector2 offset = offsetFromDrone;
        if (spawnTowardPlayer && player != null)
        {
            float side = Mathf.Sign(player.position.x - startPos.x);
            offset.x = Mathf.Abs(offset.x) * side;
        }

        Vector2 pos = startPos + offset;

        if (snapToGround)
        {
            RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.down, maxDropDistance, groundLayers);
            if (hit.collider != null)
                pos.y = hit.point.y + heightAboveGround;
        }

        return pos;
    }

    void PlaceBottomOnGround(Transform t, float groundY)
    {
        Bounds b;
        var col = t.GetComponentInChildren<Collider2D>();
        if (col != null) b = col.bounds;
        else
        {
            var sr = t.GetComponentInChildren<SpriteRenderer>();
            if (sr == null) return;
            b = sr.bounds;
        }
        t.position += Vector3.up * (groundY - b.min.y + heightAboveGround);
    }

    // Shows where the spawner will appear when you select the drone in the Scene view.
    void OnDrawGizmosSelected()
    {
        Vector2 origin = Application.isPlaying ? startPos : (Vector2)transform.position;
        Gizmos.color = Color.cyan;

        if (spawnPoint != null)
        {
            Gizmos.DrawWireSphere(spawnPoint.position, 0.3f);
            return;
        }

        Vector2 right = origin + new Vector2(Mathf.Abs(offsetFromDrone.x), offsetFromDrone.y);
        Vector2 left = origin + new Vector2(-Mathf.Abs(offsetFromDrone.x), offsetFromDrone.y);
        Gizmos.DrawWireSphere(right, 0.3f);
        if (spawnTowardPlayer) Gizmos.DrawWireSphere(left, 0.3f);
        if (snapToGround)
        {
            Gizmos.DrawLine(right, right + Vector2.down * maxDropDistance);
            if (spawnTowardPlayer) Gizmos.DrawLine(left, left + Vector2.down * maxDropDistance);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
