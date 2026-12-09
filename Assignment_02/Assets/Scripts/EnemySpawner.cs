using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] enemyPrefabs;
    public Transform spawnPoint;
    public GameUIManager uiManager;

    private void Start()
    {
        if (!IsSetUpCorrectly())
        {
            return;
        }
        SpawnRandomEnemy();
    }

    private bool IsSetUpCorrectly()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError(gameObject.name + ": no enemy prefabs assigned");
            return false;
        }
        if (!spawnPoint)
        {
            Debug.LogError(gameObject.name + ": no spawn point assigned");
            return false;
        }
        return true;
    }

    private void SpawnRandomEnemy()
    {
        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null)
        {
            Debug.LogError(gameObject.name + ": an entry in enemyPrefabs is empty");
            return;
        }
        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        ConnectToUI(enemy);
    }

    // a prefab can't point at an object in the scene, so the spawner gives the new enemy the scene's UI
    private void ConnectToUI(GameObject enemy)
    {
        HealthScript health = enemy.GetComponent<HealthScript>();
        if (health)
        {
            health.uiManager = uiManager;
        }
    }
}
