using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevelManager : MonoBehaviour
{
    public TMP_Text playerCurrentLevel;
    public GameObject player;
    public PlayerMovment1 playerMovementScript;
    public playerJump playerJumpScript;
    [SerializeField] public int playerLevel = 0;
    //[SerializeField] 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerJumpScript.canDoubleJump = false;
        Debug.Log("movespeed set to 7");
        playerMovementScript.speed = 7f;

    }

    // Update is called once per frame
    void Update()
    {

    }


    [ContextMenu("Level Up Player")]
    public void levelUp()
    {
        if (playerLevel == 0)
        {
            Debug.Log("Player is lv 1");
            playerLevel++;
            playerMovementScript.speed = 10f;
            playerCurrentLevel.text = playerLevel.ToString();
        }
        else if (playerLevel == 1)
        {
            Debug.Log("Player is lv 2");
            playerLevel++;
            playerMovementScript.speed = 12f;
            playerJumpScript.canDoubleJump = true;
            playerCurrentLevel.text = playerLevel.ToString();
        }
        else if (playerLevel == 2)
        {
            Debug.Log("Player is lv 3");
            playerLevel++;
            playerMovementScript.speed = 15f;
            playerCurrentLevel.text = playerLevel.ToString();
        }
       
        

        
    }
}
