using UnityEngine;

public class Droid02Health : MonoBehaviour
{
    private Animator anim;
    public GameObject expItem;

    [Header("Health")]
    public float currentHealth = 50f;

    public bool IsDead { get; private set; }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        if (anim == null) anim = GetComponent<Animator>();
        anim.ResetTrigger("Hurt");
        anim.SetBool("isMoving", false);
        anim.SetTrigger("Death");
        // The controller's Death transition has an exit-time gate and can be
        // missed, so play the death state directly as well.
        anim.Play("Droid02DeathAnime");

        // Spawn the EXP item at the enemy's position
        Vector3 expSpawnPoint = transform.position + new Vector3(0, 0.5f, 0); // Adjust the offset as needed
        Instantiate(expItem, expSpawnPoint, Quaternion.identity);

        // Stop the movement script and collider so nothing interrupts the clip or
        // leaves a corpse that still blocks bullets.
        Droid02Movement movement = GetComponent<Droid02Movement>();
        if (movement != null) movement.enabled = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = UnityEngine.Vector2.zero;

        // The death clip loops and has no destroy event, so clean up after it.
        Invoke(nameof(DestroyAfterDeath), 0.75f);
    }

    private void DestroyAfterDeath()
    {
        Destroy(gameObject);
    }

    public void TakeHit(float damageReceived)
    {
        if (IsDead) return;
        if (anim == null) anim = GetComponent<Animator>(); // may be hit before Start on spawn frame

        anim.SetTrigger("Hurt");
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
