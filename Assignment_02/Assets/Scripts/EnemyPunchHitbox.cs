using UnityEngine;

public class EnemyPunchHitbox : MonoBehaviour
{
    private static string PlayerTag = "Player";

    public int damage = 30;

    private void Awake()
    {
        if (damage <= 0)
        {
            Debug.LogError(gameObject.name + " has negative damage");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(PlayerTag))
        {
            HealthScript playerHealth = other.GetComponent<HealthScript>();
            if (!playerHealth)
            {
                Debug.LogError(PlayerTag + " has no HealthScript attached");
                return;
            }
            playerHealth.TakeDamage(damage);
        }
    }
}
