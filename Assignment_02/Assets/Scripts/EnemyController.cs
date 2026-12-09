using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private static string PlayerTag = "Player";
    
    public float moveSpeed = 2.0f;
    public Rigidbody2D player;
    public float attackCooldown = 2.0f;
    public float blinkDuration = 1.0f;
    public int blinkCount = 4;
    
    private static string HurtTrigger = "Hurt";
    private static string DieTrigger = "Die";
    private static string HurtStateName = "EnemyHurt";
    private static string AttackTrigger = "Attack";
    private static string DieStateName = "EnemyDie";

    private SpriteRenderer spriteRenderer;
    private HealthScript health;
    private int lastKnownHealth;
    private bool isHurt;
    private bool isDead;
    private Animator animator;
    private Coroutine attackRoutine;
    private Rigidbody2D rb;
    private bool playerInRange;
    private float originalScaleX;
    private HealthScript playerHealth;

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
        
        animator = GetComponent<Animator>();
        if (!animator)
        {
            Debug.LogError("null animator");
        }

        if (attackCooldown < 0.0f)
        {
            Debug.LogError("negative cooldown");
        }

        health = GetComponent<HealthScript>();
        if (!health)
        {
            Debug.LogError("null health script");
        }
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (!spriteRenderer)
        {
            Debug.LogError("null sprite renderer");
        }

        if (blinkCount <= 0)
        {
            Debug.LogError("non positive blinkCount");
        }

        if (blinkDuration < 0)
        {
            Debug.LogError("negative blinkDuration");
        }

        if (player)
        {
            playerHealth = player.GetComponent<HealthScript>();
        }
    }

    private void Start()
    {
        if (health)
        {
            lastKnownHealth = health.GetCurrentHealth();
        }
    }

    private void Update()
    {
        if (IsPlayerDead())
        {
            StopAttacking();
        }
        RecoverFromHurt();
        DetectHealthChanges();
    }
    
    private bool IsPlayerDead()
    { 
        return playerHealth != null && playerHealth.IsDead();
    }

    private void RecoverFromHurt()
    {
        if (!isHurt)
        {
            return;
        }
        
        // wait for the hurt animation to finish to keep attacking
        if (UtilityFunctions.IsAnimationFinished(animator, HurtStateName)) 
        {
            isHurt = false;
            if (playerInRange)
            {
                StartAttacking();
            }
        }
    }

    private void DetectHealthChanges()
    {
        if (!health || isDead)
        {
            return;
        }

        if (health.IsDead())
        {
            // so if the last blow is a killing blow, play death animation instead of hurt animation
            Die();
            return;
        }
        
        int currentHealth = health.GetCurrentHealth();
        if (currentHealth < lastKnownHealth)
        {
            lastKnownHealth = currentHealth;
            GetHurt();
        }
    }

    private void GetHurt()
    {
        // we're making it so that hurt state cancels current attack (an interrupt of sorts)
        isHurt = true;
        StopAttacking();
        animator.SetTrigger(HurtTrigger);
    }

    private void Die()
    {
        isDead = true;
        StopAttacking();
        animator.SetTrigger(DieTrigger);
        StartCoroutine(BlinkAndDisappear());
    }
    
    // bonus blinking death animation
    private IEnumerator BlinkAndDisappear()
    {
        // wait for the Die state
        yield return null;
        
        // wait till death animation finishes
        while (!UtilityFunctions.IsAnimationFinished(animator, DieStateName))
        {
            yield return null;
        }
        
        // each blink will have 2 halves to give blinking effect
        float halfBlink = blinkDuration / (blinkCount * 2);
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(halfBlink);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(halfBlink);
        }
        
        // destroy after blinking duration ends
        Destroy(gameObject);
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
        if (playerInRange)
        {
            StartAttacking();
        }
        else
        {
            StopAttacking();
        }
    }

    private void StartAttacking()
    {
        if (isHurt || isDead || IsPlayerDead())
        {
            return;
        }
        
        if (attackRoutine == null)
        {
            attackRoutine = StartCoroutine(AttackLoop());
        }
    }

    private void StopAttacking()
    {
        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            // wait for the cooldown to punch again
            animator.SetTrigger(AttackTrigger);
            yield return new WaitForSeconds(attackCooldown);
        }
    }

    private bool CanMove()
    {
        // if we can find the player, and he's still not in punching range, we keep moving towards it, otherwise we're
        // either can't find the player or already in punching range so no need to move
        return player && !playerInRange && !isHurt && !isDead && !IsPlayerDead();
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
