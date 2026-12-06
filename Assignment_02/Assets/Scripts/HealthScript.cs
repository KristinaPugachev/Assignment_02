using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead;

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

    // Calculates the object's health and death state according to the taken damage.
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
        }
    }
}
