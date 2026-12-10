using System;
using UnityEngine;
using UnityEngine.UI;
public class HUD : MonoBehaviour

{
    [SerializeField] private Slider healthBar;
    private int maxHealth;
    private void SetupHealthBar(GameObject player)
    {
        if (healthBar == null || healthBar.targetGraphic == null || player == null) return;
        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
        if (playerHealth == null) return;

        healthBar.value = healthBar.maxValue;
        maxHealth = playerHealth.maxHealth;
    }
    private void UpdateHealthBar(int currentHealth)
    {
        if (healthBar == null || healthBar.targetGraphic == null || maxHealth <= 0) return;
        healthBar.value = (float)currentHealth / maxHealth;
        healthBar.value = Mathf.Clamp01(healthBar.value);
    }

    private void OnEnable()
    {
        GameController.OnPlayerSpawned += SetupHealthBar;
        PlayerHealth.OnPlayerTakeDamage += UpdateHealthBar;
    }

    private void OnDisable()
    {
        GameController.OnPlayerSpawned -= SetupHealthBar;
        PlayerHealth.OnPlayerTakeDamage -= UpdateHealthBar; 
    }
}
