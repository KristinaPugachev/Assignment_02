using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead;
    
    public GameUIManager uiManager;
    private string playerTag = "Player";
    private string enemyTag = "Enemy";

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.Log(gameObject.name + ": maxHealth was <= 0. Resetting to 100.");
            maxHealth = 100;
        }

        currentHealth = maxHealth;
        isDead = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(gameObject.name + " current health: " + currentHealth);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }

    // Updates health, death state, and end-game UI when health reaches zero.
    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }
        if (damageAmount <= 0)
        {
            Debug.Log(gameObject.name + ": TakeDamage called with non-positive value: " + damageAmount);
            return;
        }
        int prevHealth = currentHealth;
        currentHealth = currentHealth - damageAmount;
        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
        if (currentHealth != prevHealth)
        {
            Debug.Log(gameObject.name + " current health: " + currentHealth);
        }
        if (currentHealth == 0)
        {
            isDead = true;

            if (uiManager != null)
            {
                if (gameObject.CompareTag(playerTag))
                {
                    uiManager.ShowYouLose();
                }
                else if (gameObject.CompareTag(enemyTag))
                {
                    uiManager.ShowYouWon();
                }
            }
        }
    }
}
