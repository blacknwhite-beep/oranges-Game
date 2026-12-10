using UnityEngine;
using System.Collections;
using System.Collections.Generic;


[RequireComponent(typeof(Rigidbody2D), typeof(TouchingDirections))]
public class DroidEnemy_01 : MonoBehaviour
{
    public float walkSpeed = 2f;
    Rigidbody2D rb;
    TouchingDirections touchingDirections;
    Animator animator;
    public GameObject expItem;

    public float currentHealth = 50f;

    [Header("Shooting")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float shootCooldown = 2f;
    public float detectRange = 6f;
    public float shootInterval = 2f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gunShot;

    float shootTimer;
    private bool isDead;

    public LayerMask playerLayer;

    [Header("Hover")]
    [SerializeField] private bool hoverEnabled = true;
    [SerializeField] private float hoverHeight = 0.25f;      // world units above the ground (~25 px at this sprite's 100 PPU)
    [SerializeField] private float hoverBobAmplitude = 0.04f; // small up/down bob so the droid reads as floating
    [SerializeField] private float hoverBobFrequency = 2f;
    [SerializeField] private float hoverSpeed = 4f;
    [SerializeField] private float groundProbeDistance = 30f;
    private Collider2D bodyCollider;

    [Header("Follow (friendly droid)")]
    [SerializeField] private float followDistance = 0.2f;      // ~20 px behind the player at 100 PPU
    [SerializeField] private float followStopDistance = 0.15f;
    [SerializeField] private float followMaxSpeed = 4f;
    [SerializeField] private float followResponsiveness = 4f;

    [Header("Vertical follow / obstacle jump")]
    [SerializeField] private float verticalFollowOffset = 0f;     // same Y level as the player
    [SerializeField] private float obstacleJumpImpulse = 7f;
    [SerializeField] private float obstacleJumpGravity = 16f;
    [SerializeField] private float obstacleStuckDelay = 0.35f;    // how long it must be blocked first
    [SerializeField] private float obstacleJumpCooldown = 1f;
    [SerializeField] private float obstacleProbeExtra = 0.1f;
    private float stuckTimer;
    private float nextJumpTime;
    private bool jumpActive;
    private float jumpVelocity;

    private bool isFriendly;
    private Transform playerTransform;
    private SpriteRenderer playerSprite;
    private SpriteRenderer spriteRenderer;

    float cooldownTimer;

    public enum WalkableDirection { Left, Right }

    private Vector2 walkDirectionVector = Vector2.left;
    private WalkableDirection _walkDirection = WalkableDirection.Left;

    public WalkableDirection WalkDirection
    {
        get { return _walkDirection; }
        set
        {
            if (_walkDirection != value)
            {
                // Direction flipped
                _walkDirection = value;
                walkDirectionVector = (value == WalkableDirection.Right) ? Vector2.right : Vector2.left;

                // Assumes the sprite art faces right by default; swap the signs if yours faces left
                float facing = (value == WalkableDirection.Right) ? 1f : -1f;
                Vector3 s = transform.localScale;
                transform.localScale = new Vector3(Mathf.Abs(s.x) * facing, s.y, s.z);

            }

            _walkDirection = value;


        }
    }

    float GetDistanceFromGround()
    {
        RaycastHit hit;
        // Cast a ray straight down from the character position
        if (Physics.Raycast(transform.position, -Vector3.up, out hit, Mathf.Infinity))
        {
            return hit.distance; // Distance to the ground surface
        }
        return -1f; // No ground found
    }

    /// <summary>
    /// Direction for the friendly droid's shots: the nearest enemy that isn't an
    /// ally (allies are tagged Player). Falls back to the walking direction when
    /// no enemy is in range.
    /// </summary>
    [System.Obsolete]
    private Vector2 GetAimDirection()
    {
        Vector2 origin = firePoint != null ? (Vector2)firePoint.position : (Vector2)transform.position;
        float bestDist = detectRange;
        Vector2 aimPoint = default;
        bool found = false;

        // Any enemy type is a valid target, not just DroidEnemy_01. Allies are
        // tagged Player and are skipped, as are droids that are already dead.
        foreach (MonoBehaviour candidate in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None))
        {
            if (candidate == null || candidate.gameObject == gameObject || candidate.CompareTag("Player")) continue;

            bool dead;
            if (candidate is DroidEnemy_01 droid)
            {
                if (droid == this) continue;
                dead = droid.currentHealth <= 0f;
            }
            else if (candidate is Droid01Health h1) dead = h1.IsDead;
            else if (candidate is Droid02Health h2) dead = h2.IsDead;
            else if (candidate is Droid03Health h3) dead = h3.IsDead;
            else if (candidate is DroneHealth drone) dead = drone.IsDead;
            else continue;

            if (dead) continue;

            float dist = Vector2.Distance(origin, candidate.transform.position);
            if (dist < bestDist)
            {
                bestDist = dist;
                aimPoint = (Vector2)candidate.transform.position + Vector2.up * 0.15f;
                found = true;
            }
        }

        if (!found)
            return walkDirectionVector.sqrMagnitude > 0f ? walkDirectionVector.normalized : Vector2.right;

        Vector2 aim = aimPoint - origin;
        return aim.sqrMagnitude < 0.0001f ? Vector2.right : aim.normalized;
    }

    [System.Obsolete]
    public void FireProjectile()
    {
        // 1. Stop immediately if the Inspector slots are empty
        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Missing projectile or firepoint in the Inspector!");
            return;
        }

        GameObject p = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        // 1b. The friendly droid uses the player's bullet prefab. Aim it at the nearest
        // real enemy instead of letting ProjectileShoot fire blindly to the right.
        ProjectileShoot allyBullet = p.GetComponent<ProjectileShoot>();
        if (allyBullet != null)
        {
            allyBullet.SetDirection(GetAimDirection());
            return;
        }

        // 2. Try to shoot it as a standard enemy Droid bullet
        DroidProjectile droidBullet = p.GetComponent<DroidProjectile>();
        if (droidBullet != null)
        {
            droidBullet.SetStraightVelocity(walkDirectionVector);
        }
        else
        {
            // 3. If it is the Player's bullet (used by the Ally), apply velocity directly to its Rigidbody
            Rigidbody2D rb = p.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // Adjust the '10f' to match whatever your normal player bullet speed is
                rb.linearVelocity = walkDirectionVector * 10f;
            }
        }
        audioSource.PlayOneShot(gunShot);
    }

    [System.Obsolete]
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingDirections = GetComponent<TouchingDirections>();
        animator = GetComponent<Animator>();
        bodyCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // The friendly droid is tagged Player, unlike the regular enemies. Find the
        // real player by its movement component (not by tag, which would match us).
        isFriendly = CompareTag("Player");
        if (isFriendly)
        {
            foreach (PlayerMovementState p in FindObjectsByType<PlayerMovementState>(FindObjectsSortMode.None))
            {
                if (p.gameObject == gameObject || !p.CompareTag("Player")) continue;
                playerTransform = p.transform;
                playerSprite = p.GetComponent<SpriteRenderer>();
                break;
            }
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return; // stop walking/hovering so the death clip plays undisturbed
        if (isFriendly)
            FollowPlayerAndFace();
        else
            rb.linearVelocity = new Vector2(walkDirectionVector.x * walkSpeed, rb.linearVelocity.y);

        animator.SetBool("isMoving", Mathf.Abs(rb.linearVelocity.x) > 0.01f);
        UpdateHover();
    }

    /// <summary>
    /// Friendly droid trails the player and mirrors the direction the player's
    /// sprite faces on the X axis. Vertical movement stays with UpdateHover().
    /// </summary>
    private void FollowPlayerAndFace()
    {
        if (playerTransform == null) return;

        bool playerFacesLeft = playerSprite != null && playerSprite.flipX;
        float behind = playerFacesLeft ? 1f : -1f;
        float targetX = playerTransform.position.x + behind * followDistance;
        float dx = targetX - rb.position.x;
        bool needsToMove = Mathf.Abs(dx) > followStopDistance;
        float vx = needsToMove
            ? Mathf.Clamp(dx * followResponsiveness, -followMaxSpeed, followMaxSpeed)
            : 0f;
        rb.linearVelocity = new Vector2(vx, rb.linearVelocity.y);

        // Jump only when something actually blocks us from reaching the follow
        // spot — never just because the player jumped.
        if (needsToMove && !jumpActive && Time.time >= nextJumpTime && IsBlockedAhead(dx))
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer >= obstacleStuckDelay) StartObstacleJump();
        }
        else
        {
            stuckTimer = 0f;
        }

        if (spriteRenderer == null) return;
        float facing = playerFacesLeft ? -1f : 1f;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * facing;
        transform.localScale = s;
    }

    /// <summary>True when a solid obstacle is directly in the direction of travel.</summary>
    private bool IsBlockedAhead(float dx)
    {
        if (bodyCollider == null || Mathf.Abs(dx) < 0.01f) return false;

        Vector2 dir = new Vector2(Mathf.Sign(dx), 0f);
        Vector2 center = bodyCollider.bounds.center;
        float reach = bodyCollider.bounds.extents.x + obstacleProbeExtra;
        float halfH = bodyCollider.bounds.extents.y;
        float feetY = bodyCollider.bounds.min.y;

        // Probe several heights: a short step can sit entirely below the collider
        // centre, and a tall wall sits above it. Ignore the floor the droid is
        // hovering over — that is not an obstacle to climb.
        float[] heights = { 0f, -halfH * 0.5f, -halfH * 0.9f, halfH * 0.5f };
        foreach (float h in heights)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(center + Vector2.up * h, dir, reach);
            foreach (RaycastHit2D hit in hits)
            {
                if (hit.collider == null || hit.collider == bodyCollider) continue;
                if (hit.point.y <= feetY + 0.1f) continue; // at/below our feet: walkable floor
                if (hit.collider.CompareTag("Ground") || hit.collider.gameObject.layer == LayerMask.NameToLayer("Wall"))
                    return true;
            }
        }
        return false;
    }

    private void StartObstacleJump()
    {
        jumpActive = true;
        jumpVelocity = obstacleJumpImpulse;
        nextJumpTime = Time.time + obstacleJumpCooldown;
        stuckTimer = 0f;
        SpawnRocketBoost();
    }

    /// <summary>
    /// Keeps the droid just above whatever ground is beneath it instead of
    /// drifting around at a fixed high altitude. Gravity stays off (the Rigidbody2D
    /// has gravityScale 0), so the vertical position is driven here. Only the
    /// visual hover changes; walking/detection/shooting are untouched.
    /// </summary>
    private void UpdateHover()
    {
        if (!hoverEnabled || rb == null || bodyCollider == null) return;

        // Distance from the transform origin down to the bottom of the collider,
        // in world units (the sprite/collider are scaled up on the transform).
        Bounds bounds = bodyCollider.bounds;
        float bottomOffsetY = (bounds.center.y - transform.position.y) - bounds.extents.y;

        // Look for the closest ground surface below the droid, ignoring its own body.
        Vector2 origin = new Vector2(rb.position.x, rb.position.y + bottomOffsetY - 0.05f);
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.down, groundProbeDistance);
        float groundY = float.NegativeInfinity;
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == bodyCollider) continue;
            if (hit.collider.CompareTag("Ground") && hit.point.y > groundY)
                groundY = hit.point.y;
        }

        float bob = Mathf.Sin(Time.time * hoverBobFrequency) * hoverBobAmplitude;
        float targetY;

        if (isFriendly && playerTransform != null)
        {
            // An obstacle jump takes over from the normal hover until it lands.
            if (jumpActive)
            {
                jumpVelocity -= obstacleJumpGravity * Time.fixedDeltaTime;
                if (jumpVelocity <= 0f)
                {
                    jumpActive = false;
                }
                else
                {
                    // Full arc: don't cap it at the player's height, or a low step
                    // would still block the droid.
                    float jumpY = rb.position.y + jumpVelocity * Time.fixedDeltaTime;
                    rb.position = new Vector2(rb.position.x, jumpY);
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                    return;
                }
            }

            // Follow the player vertically (2D "level" is Y) without jumping —
            // the rocket is reserved for getting over obstacles.
            targetY = playerTransform.position.y + verticalFollowOffset + bob;
            if (!float.IsNegativeInfinity(groundY))
                targetY = Mathf.Max(targetY, groundY + hoverHeight - bottomOffsetY + bob);
        }
        else
        {
            if (float.IsNegativeInfinity(groundY)) return; // over a gap: keep current altitude
            targetY = groundY + hoverHeight - bottomOffsetY + bob;
        }

        float newY = Mathf.MoveTowards(rb.position.y, targetY, hoverSpeed * Time.fixedDeltaTime);
        rb.position = new Vector2(rb.position.x, newY);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
    }

    /// <summary>Short downward exhaust puff spawned directly under the droid.</summary>
    private void SpawnRocketBoost()
    {
        GameObject fx = new GameObject("RocketBoostFX");
        fx.transform.position = new Vector3(rb.position.x, bodyCollider.bounds.min.y, 0f);

        ParticleSystem ps = fx.AddComponent<ParticleSystem>();
        ParticleSystem.MainModule main = ps.main;
        main.duration = 0.35f;
        main.loop = false;
        main.startLifetime = 0.3f;
        main.startSpeed = 3.5f;
        main.startSize = 0.22f;
        main.startColor = new Color(1f, 0.6f, 0.15f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        ParticleSystem.EmissionModule emission = ps.emission;
        emission.rateOverTime = 80f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 12) });

        ParticleSystem.ShapeModule shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 15f;
        shape.radius = 0.15f;
        shape.rotation = new Vector3(180f, 0f, 0f); // exhaust fires downward

        ParticleSystemRenderer renderer = fx.GetComponent<ParticleSystemRenderer>();
        Material mat = Resources.GetBuiltinResource<Material>("Default-Particle.mat");
        if (mat == null)
        {
            Shader shader = Shader.Find("Particles/Standard Unlit");
            if (shader != null) mat = new Material(shader);
        }
        if (mat != null) renderer.material = mat;

        ps.Play();
        Destroy(fx, 0.8f);
    }

    public void Shoot() => animator.SetTrigger("shoot");

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        animator.ResetTrigger("hurt");
        animator.SetTrigger("dead");
        animator.Play("Droid_Death"); // has the DestroyBot animation event
        GetComponent<Collider2D>().enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        
        // Spawn the EXP item at the enemy's position
        Vector3 expSpawnPoint = transform.position + new Vector3(0, 0.5f, 0); // Adjust the offset as needed
        Instantiate(expItem, expSpawnPoint, Quaternion.identity);

        // Fallback in case the animation event is missed (e.g. the clip is interrupted).
        Invoke(nameof(DestroyBot), 1f);
    }


    public void DestroyBot()
    {
        Destroy(gameObject);
    }

    public void TakeHit(float damageRecieved)
    {
        if (isDead) return;
        animator.SetTrigger("hurt");
        currentHealth -= damageRecieved;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        WalkDirection = WalkableDirection.Left;

        GetDistanceFromGround();

        // Only the player passes through the friendly droid. This is a per-pair
        // ignore, so ground, enemies, walls and projectiles still collide normally.
        if (isFriendly && playerTransform != null)
        {
            Collider2D[] allyColliders = GetComponents<Collider2D>();
            Collider2D[] playerColliders = playerTransform.GetComponentsInChildren<Collider2D>();
            foreach (Collider2D allyCol in allyColliders)
                foreach (Collider2D playerCol in playerColliders)
                    Physics2D.IgnoreCollision(allyCol, playerCol, true);
        }
    }






    // Update is called once per frame
    void Update()
    {
        if (isDead) return; // don't fire again and interrupt the death animation
        cooldownTimer -= Time.deltaTime;
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Shoot();
            shootTimer = shootInterval;
        }

    }
}