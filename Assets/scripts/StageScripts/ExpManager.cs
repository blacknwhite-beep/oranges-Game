using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ExpManager : MonoBehaviour
{
    public TMP_Text playerCurrentLevel;
    public GameObject player;
    public PlayerMovment1 playerMovementScript;
    public playerJump playerJumpScript;
    [SerializeField] public int playerLevel = 0;
    [SerializeField] public int playerEXP = 0;
    [SerializeField] public int expToNextLevel = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerJumpScript.canDoubleJump = false;
        Debug.Log("movespeed set to 7");
        playerMovementScript.speed = 7f;
        expToNextLevel = 2; // Set the initial threshold for leveling up to level 1

    }

    // Update is called once per frame
    void Update()
    {

    }


    [ContextMenu("Level Up Player")]
    public void levelUp()
    {
        if (playerLevel == 0 && playerEXP >= expToNextLevel)
        {
            Debug.Log("Player is lv 1");
            playerLevel++;
            playerMovementScript.speed = 10f;
            playerCurrentLevel.text = playerLevel.ToString();

            playerEXP = 0; // Reset playerEXP to 0 after leveling up
            expToNextLevel = 3; // Set the new threshold for leveling up to level 2
        }
        else if (playerLevel == 1 && playerEXP >= expToNextLevel)
        {
            Debug.Log("Player is lv 2");
            playerLevel++;
            playerMovementScript.speed = 12f;
            playerJumpScript.canDoubleJump = true;
            playerCurrentLevel.text = playerLevel.ToString();

            playerEXP = 0; // Reset playerEXP to 0 after leveling up
            expToNextLevel = 5; // Set the new threshold for leveling up to level 3
        }
        else if (playerLevel == 2 && playerEXP >= expToNextLevel)
        {
            Debug.Log("Player is lv 3");
            playerLevel++;
            playerMovementScript.speed = 15f;
            playerCurrentLevel.text = playerLevel.ToString();

            
        }
       
        

        
    }
}
