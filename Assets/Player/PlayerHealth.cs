using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    
    [Header("UI Reference")]
    public Image playerHpBar;

    [HideInInspector] public bool isDead = false; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHpBar();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return; 

        currentHealth -= damage;
        UpdateHpBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHpBar()
    {
        if (playerHpBar != null)
        {
            playerHpBar.fillAmount = currentHealth / maxHealth;
        }
    }

    void Die()
    {
        isDead = true;
    }

}