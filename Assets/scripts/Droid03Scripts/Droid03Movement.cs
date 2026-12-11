using UnityEngine;
using MS = Droid03MovementState.MovementState;


public class Droid03Movement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Droid03Health health;          // was Droid01Health (bug)
    private Droid03MovementState state;
    private float lostTimer;
    private Transform lastTarget;

    [Header("Movement")]
    public float walkSpeed = 2f;
    public float stopDistance = 1f;
    public float loseTargetDelay = 0.75f;

    [Header("Detection")]
    public DetectionZone detectionZone;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        health = GetComponent<Droid03Health>();
        state = GetComponent<Droid03MovementState>();


    }

    // Update is called once per frame
    void Update()
    {
        if (health != null && health.IsDead) { StopX(); return; }

        // Track the target (unchanged)
        if (detectionZone != null && detectionZone.Target != null)
        {
            lastTarget = detectionZone.Target;
            lostTimer = loseTargetDelay;
        }
        else if (lastTarget != null)
        {
            lostTimer -= Time.deltaTime;
            if (lostTimer <= 0f) lastTarget = null;
        }

        // Attacking / hurt / countdown: stand still and don't touch the animation
        if (!state.CanMove) { StopX(); return; }

        if (lastTarget != null)
        {
            float dx = lastTarget.position.x - transform.position.x;
            sr.flipX = dx > 0;

            if (Mathf.Abs(dx) > stopDistance)
            {
                rb.linearVelocity = new Vector2(Mathf.Sign(dx) * walkSpeed, rb.linearVelocity.y);
                state.RequestState(MS.Move);
                return;
            }
        }
        StopX();
        state.RequestState(MS.Idle);

    }

    void StopX() => rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
}

