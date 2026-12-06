using UnityEngine;

public class PunchHitbox : MonoBehaviour
{
    private Player player;
    
    private void Awake()
    {
        player = GetComponentInParent<Player>();
        if (player == null)
        {
            Debug.Log($"{gameObject.name}: Could not find Player in parent.");
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (player == null || other == null)
        {
            return;
        }
        player.TryHitEnemy(other);
    }
}
