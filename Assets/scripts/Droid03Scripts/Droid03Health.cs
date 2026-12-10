using UnityEngine;
using MS = Droid03MovementState.MovementState;

public class Droid03Health : MonoBehaviour
{
    private Droid03MovementState state;
    public GameObject expItem;

    [Header("Health")]
    public float currentHealth = 50f;

    public bool IsDead { get; private set; }

    void Awake()
    {
        state = GetComponent<Droid03MovementState>();
    }



    public void TakeHit(float damageReceived)
    {
        if (IsDead) return;

        currentHealth -= damageReceived;
        if (currentHealth <= 0f) { Die(); return; }

        state.RequestState(MS.Hurt);
    }

    public void Die()
    {
        if (IsDead) return;
        IsDead = true;
        state.RequestState(MS.Death);

        Droid03Movement movement = GetComponent<Droid03Movement>();
        if (movement != null) movement.enabled = false;
        Droid03Attack attack = GetComponent<Droid03Attack>();
        if (attack != null) attack.enabled = false;
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // Spawn the EXP item at the enemy's position
        Vector3 expSpawnPoint = transform.position + new Vector3(0, 0.5f, 0); // Adjust the offset as needed
        Instantiate(expItem, expSpawnPoint, Quaternion.identity);

        Invoke(nameof(DestroyAfterDeath), 0.4f); // Droid03Death clip is 0.35 s


    }

    private void DestroyAfterDeath() => Destroy(gameObject);

}




    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

