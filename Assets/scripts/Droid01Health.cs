using UnityEngine;

public class Droid01Health : MonoBehaviour
{
    private Animator anim;

    [Header("Health")]
    public float currentHealth = 50f;

    public bool IsDead { get; private set; }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        if (anim == null) anim = GetComponent<Animator>();
        anim.SetBool("isMoving", false);
        anim.SetTrigger("dead");
        anim.Play("Droid_Death"); // has a DestroyBot animation event

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = UnityEngine.Vector2.zero;

        // Fallback if the prefab has no DestroyBot handler for the animation event.
        Invoke(nameof(DestroyAfterDeath), 0.65f);
    }

    private void DestroyAfterDeath()
    {
        Destroy(gameObject);
    }

    public void TakeHit(float damageReceived)
    {
        if (IsDead) return;
        if (anim == null) anim = GetComponent<Animator>(); // may be hit before Start on spawn frame

        anim.SetTrigger("hurt");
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
