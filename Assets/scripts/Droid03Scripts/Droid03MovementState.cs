using UnityEngine;

public class Droid03MovementState : MonoBehaviour
{
    public enum MovementState
    {
        Idle,
        Move,
        Attack,
        Hurt,
        Death,
        Countdown
    }

    public MovementState currentMovementState { get; private set; } = MovementState.Idle;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidBody;

    private const float attackStateTimeout = 0.85f; 
    private const float hurtStateTimeout = 0.45f;
    private float transientStateStart;

    public bool CanMove => currentMovementState == MovementState.Idle ||
                           currentMovementState == MovementState.Move;

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (rigidBody == null) rigidBody = GetComponent<Rigidbody2D>();
    }

    // Attack and Hurt end on their own and fall back to Idle
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetState(MovementState.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        // Attack and Hurt end on their own and fall back to Idle
        float timeout = currentMovementState switch
        {
            MovementState.Attack => attackStateTimeout,
            MovementState.Hurt => hurtStateTimeout,
            _ => -1f
        };

        if (timeout > 0f && Time.time - transientStateStart >= timeout)
            SetState(MovementState.Idle);

    }

    public bool RequestState(MovementState newState)
    {
        if (currentMovementState == MovementState.Death) return false;      // nothing overrides death
        if (Priority(newState) < Priority(currentMovementState)) return false; // e.g. Move can't cancel Attack

        bool transient = newState == MovementState.Attack || newState == MovementState.Hurt;
        if (newState == currentMovementState && !transient) return true;    // already playing it

        SetState(newState);
        return true;
    }

    private void SetState(MovementState newState)
    {
        currentMovementState = newState;
        transientStateStart = Time.time;
        animator.Play(ClipName(newState), 0, 0f);

        if (newState == MovementState.Attack || newState == MovementState.Hurt || newState == MovementState.Death)
            rigidBody.linearVelocity = new Vector2(0f, rigidBody.linearVelocity.y);
    }

    private static int Priority(MovementState s) => s switch
    {
        MovementState.Idle or MovementState.Move => 0,
        MovementState.Attack => 1,
        MovementState.Hurt => 2,   // getting hit interrupts an attack
        MovementState.Countdown => 3,
        MovementState.Death => 4,
        _ => 0
    };

    private static string ClipName(MovementState s) => "Droid03" + s;


}
