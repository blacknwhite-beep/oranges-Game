using UnityEngine;

public class ExpTriggerScript : MonoBehaviour
{

    public ExpManager expManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        expManager = GameObject.FindGameObjectWithTag("ExpManager").GetComponent<ExpManager>();
        Debug.Log("ExpManager found and assigned in ExpTriggerScript");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Exp Triggered");
        if (collision.gameObject.layer == 3)
        {
            expManager.playerEXP += 1;
            Debug.Log("Exp Added");

            expManager.levelUp();
            Debug.Log("Level Up Check Called");

            Destroy(gameObject);
        }
    }
}
