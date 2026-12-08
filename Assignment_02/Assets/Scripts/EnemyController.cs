using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private static string PlayerTag = "Player";
    
    public float moveSpeed = 2.0f;
    public Rigidbody2D player;

    private Rigidbody2D rb;
    private bool playerInRange;
    private float originalScaleX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!rb)
        {
            Debug.LogError("null rigidbody2D");
        }

        if (!player)
        {
            // if player isn't assigned, try to find it
            GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
            // if found, get its rb
            if (playerObject)
            {
                player = playerObject.GetComponent<Rigidbody2D>();
                // check if the player actually has a rb
                if (!player)
                {
                    Debug.LogError("null player rb");
                }
            }
            else
            {
                Debug.LogError("no player found");
            }
        }
        
        // save the scale of x
        originalScaleX = transform.localScale.x;

        // check if movement speed is non positive
        if (moveSpeed <= 0)
        {
            Debug.Log(gameObject.name + " movement speed is non positive");
        }
    }

    private void FixedUpdate()
    {
        if (CanMove())
        {
            MoveTowardPlayer();
        }
    }
    
    public void SetPlayerInRange(bool value)
    {
        playerInRange = value;
    }

    private bool CanMove()
    {
        // if we can find the player, and he's still not in punching range, we keep moving towards it, otherwise we're
        // either can't find the player or already in punching range so no need to move
        return player && !playerInRange;
    }

    private void MoveTowardPlayer()
    {
        // make a vector set its direction using the position of the player and enemy (self), then normalize
        // move a step towards the player (using 1 time unit as 1 step), and make sure the enemy is facing the player
        Vector2 direction = (player.position - rb.position).normalized;
        rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        FacePlayer(direction.x);
    }
    
    private void FacePlayer(float directionX)
    {
        // set the x axis to face towards the player
        if (directionX < 0)
        {
            SetScaleX(-originalScaleX);
        } else if (directionX > 0)
        {
            SetScaleX(originalScaleX);
        }
    }

    private void SetScaleX(float x)
    {
        transform.localScale = new Vector3(x, transform.localScale.y, transform.localScale.z);
    }
}
