// This class is used just to notify the enemy that the player entered its range
using UnityEngine;

public class EnemyRangeDetector : MonoBehaviour
{
    private static string PlayerTag = "Player";

    public EnemyController enemy;

    private void Awake()
    {
        if (enemy == null)
        {
            Debug.LogError(gameObject.name + ": null enemy, go set the EnemyController from the editor");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // without an enemy to notify there's nothing to do (and calling it would crash)
        if (enemy)
        {
            if (other.CompareTag(PlayerTag))
            {
                enemy.SetPlayerInRange(true);
            }
        }
        else
        {
            Debug.LogError("enemy missing");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemy)
        {
            if (other.CompareTag(PlayerTag))
            {
                enemy.SetPlayerInRange(false);
            }
        }
        else
        {
            Debug.LogError("enemy missing");
        }
    }
}
