using UnityEngine;
using MS = Droid03MovementState.MovementState;

public class Droid03Attack : MonoBehaviour
{
    private Droid03Health health;
    private Droid03MovementState state;
    private SpriteRenderer sr;
    private Transform attackTarget;

    [Header("Shoot Zone")]
    public DetectionZone shootZone;

    [Header("Shooting")]
    public float shootCooldown = 2f;
    public float projectileSpeed = 6f;
    private float nextShootTime;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = GetComponent<Droid03Health>();
        state = GetComponent<Droid03MovementState>();
        sr = GetComponent<SpriteRenderer>();
    }

    

    void Update()
    {
        if (shootZone == null) { Debug.LogWarning("shootZone not assigned"); return; }
        if (health != null && health.IsDead) return;

        if (shootZone.PlayerDetected && shootZone.Target != null && Time.time >= nextShootTime)
            StartAttack(shootZone.Target);
    }

    void StartAttack(Transform target)
    {
        if (!state.RequestState(MS.Attack)) return;   // busy (hurt, countdown, dead) -> try again next frame

        nextShootTime = Time.time + shootCooldown;
        attackTarget = target;
        sr.flipX = target.position.x > transform.position.x;   // face the target

    }

    // Called by the Animation Event, so it must be PUBLIC
    public void FireProjectile()
    {
        if (state.currentMovementState != MS.Attack) return;   // attack got interrupted

        if (projectilePrefab == null || firePoint == null)
        {
            Debug.LogWarning("Projectile Prefab or Fire Point not assigned");
            return;
        }

        float dir = attackTarget != null
            ? Mathf.Sign(attackTarget.position.x - firePoint.position.x)
            : (sr.flipX ? 1f : -1f);   // flipX = facing right, matching Droid03Movement

        GameObject p = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);

        Rigidbody2D prb = p.GetComponent<Rigidbody2D>();
        if (prb != null) prb.linearVelocity = new Vector2(dir * projectileSpeed, 0f);

        SpriteRenderer psr = p.GetComponent<SpriteRenderer>();
        if (psr != null) psr.flipX = dir < 0;
    }
}
