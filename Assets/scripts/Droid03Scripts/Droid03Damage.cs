using UnityEngine;

public class Droid03Damage : MonoBehaviour
{
    [SerializeField] private float DestroyTime = 3f;
    [SerializeField] private int damageAmount = 10;
    private Rigidbody2D rb;
    private Animator animator;
    private Collider2D col;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.gravityScale = 0f;
        col = GetComponent<Collider2D>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        SetDestroyTime();

    }

    private void SetDestroyTime()
    {
        Destroy(gameObject, DestroyTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[DroidProjectile] touched '{other.name}' tag={other.tag} layer={LayerMask.LayerToName(other.gameObject.layer)} trigger={other.isTrigger}");
        if (hasHit) return;
        if (other.GetComponent<DetectionZone>() != null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        bool hitGround = other.CompareTag("Ground") || other.gameObject.layer == LayerMask.NameToLayer("Ground");
        if (player == null && !hitGround) return;   // friendly droid, other enemies, etc. -> fly through

        hasHit = true;
        if (player != null) player.TakeDamage(damageAmount);   // PlayerHealth handles invincibility, Hurt and Death

        rb.linearVelocity = Vector2.zero;
        col.enabled = false;
        animator.SetTrigger("isHit");
    }

    public void OnImpactFinished()
    {
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
