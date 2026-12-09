using UnityEngine;

public class Droid03Health : MonoBehaviour
{
    private Animator anim;
    private string currentState;

    [Header("Health")]
    public float currentHealth = 50f;

    public bool IsDead { get; private set; }

    void ChangeState(string newState)
    {
        if (currentState == newState) return;   // already playing it
        anim.Play(newState);
        currentState = newState;
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        if (anim == null) anim = GetComponent<Animator>();
        ChangeState("Droid03Death");

        Droid03Movement movement = GetComponent<Droid03Movement>();
        if (movement != null) movement.enabled = false; // would otherwise play Idle/Move over the death clip
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = UnityEngine.Vector2.zero;

        Invoke(nameof(DestroyAfterDeath), 0.4f); // Droid03Death clip is 0.35 s
    }

    private void DestroyAfterDeath()
    {
        Destroy(gameObject);
    }

    public void TakeHit(float damageReceived)
    {
        if (IsDead) return;
        if (anim == null) anim = GetComponent<Animator>(); // may be hit before Start on spawn frame

        ChangeState("Droid03Hurt");
        currentHealth -= damageReceived;
        if (currentHealth <= 0f) Die();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
