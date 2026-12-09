using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 3.0f;
    
    private static string EnemyTag = "Enemy";
    private static string IsWalking = "IsWalking";
    private static string IsPunching = "IsPunching";
    private static string Punchstate = "PlayerPunch";
    
    private Rigidbody2D rb;
    private Animator animator;
    
    Vector2 movement = Vector2.zero;

    private float OriginalScaleX = 0;
    
    public int punchDamage = 50;
    private HealthScript healthScript;
    private bool hasDealtDamageThisPunch = false;

    public float minWalkY;
    public float maxWalkY;
    
    // caches the components the player needs and checks the Inspector values
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError(gameObject.name + ": Rigidbody2D is missing on Player.");
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError(gameObject.name + ": Animator is missing on Player.");
        }
        
        healthScript = GetComponent<HealthScript>();
        if (healthScript == null)
        {
            Debug.LogWarning(gameObject.name + ": HealthScript is missing on Player.");
        }

        OriginalScaleX = transform.localScale.x;
        ValidateSettings();
    }

    // reports Inspector values that are out of range
    private void ValidateSettings()
    {
        if (speed <= 0)
        {
            Debug.LogError(gameObject.name + ": speed must be positive.");
        }
        if (punchDamage <= 0)
        {
            Debug.LogError(gameObject.name + ": punchDamage must be positive.");
        }
        if (minWalkY > maxWalkY)
        {
            Debug.LogError(gameObject.name + ": minWalkY must not be greater than maxWalkY.");
        }
    }

    // reads input every frame: movement, punching and facing direction
    void Update()
    {
        movement = Vector2.zero;
        
        // a dead player can't walk or punch
        if (healthScript && healthScript.IsDead())
        {
            return;
        }

        var dValue = Keyboard.current.dKey.value;
        var aValue = Keyboard.current.aKey.value;
        var wValue = Keyboard.current.wKey.value;
        var sValue = Keyboard.current.sKey.value;

        var bLeftClick = Mouse.current.leftButton.wasPressedThisFrame;

        movement += dValue * Vector2.right;
        movement += aValue * Vector2.left;
        movement += wValue * Vector2.up;
        movement += sValue * Vector2.down;
        
        animator.SetBool(IsWalking, movement.sqrMagnitude > 0);

        if (!UtilityFunctions.IsAnimationFinished(animator, Punchstate))
        {
            // stand while throwing a punch
            movement = Vector2.zero;
            return;
        }
        else
            animator.SetBool(IsPunching, false);

        if (bLeftClick)
        {
            animator.SetBool(IsPunching, true);
            hasDealtDamageThisPunch = false;
        }
        
        // face the walking direction; standing still keeps the last direction
        if (movement.x < 0)
            transform.localScale = new Vector3(-OriginalScaleX, transform.localScale.y, transform.localScale.z);
        else if (movement.x > 0)
            transform.localScale = new Vector3(OriginalScaleX, transform.localScale.y, transform.localScale.z);
    }

    // moves the player through the physics system, kept on the floor
    private void FixedUpdate()
    {
        Vector2 target = rb.position + Time.fixedDeltaTime * speed * movement;
        target.y = KeepOnFloor(target.y);
        rb.MovePosition(target);
    }

    // keeps the player between the bottom of the screen and the base of the wall
    private float KeepOnFloor(float y)
    {
        if (y < minWalkY)
        {
            return minWalkY;
        }
        if (y > maxWalkY)
        {
            return maxWalkY;
        }
        return y;
    }

    // called by PunchHitbox: damages the enemy once per punch
    public void TryHitEnemy(Collider2D other)
    {
        if (other.CompareTag(EnemyTag) && animator.GetBool(IsPunching) && !hasDealtDamageThisPunch)
        {
            HealthScript enemyHealth = other.GetComponent<HealthScript>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(punchDamage);
                hasDealtDamageThisPunch = true;
            }
        }
    }
}
