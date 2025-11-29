using System;
using UnityEngine;

public class BringerOfDeath : MonoBehaviour
{
    public float walkSpeed = 3f;
    private float walkStopRate = 0.2f;
    public DectectionZone attackZone;
    public SpellDectectionZone spellZone;
    Rigidbody2D rb;
    TouchingDirection touchingDirections;
    Animator animator;
    Damageable damageable;



    public enum WalkableDirection { Left, Right }

    private WalkableDirection _walkDirection;
    private Vector2 walkDirectionVector = Vector2.right;

    public WalkableDirection WalkDirection
    {
        get { return _walkDirection; }
        set
        {
            if (_walkDirection != value)
            {
                gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x * -1, gameObject.transform.localScale.y);

                if (value == WalkableDirection.Right)
                {
                    walkDirectionVector = Vector2.right;
                }
                else if (value == WalkableDirection.Left)
                {
                    walkDirectionVector = Vector2.left;
                }
            }

            _walkDirection = value;
        }
    }

    public bool _hasTarget = false;


    public bool HasTarget
    {
        get
        {
            return _hasTarget;
        }
        private set
        {
            _hasTarget = value;
            animator.SetBool(AnimationStrings.hasTarget, value);
        }
    }

    public bool canMove
    {
        get
        {
            return animator.GetBool(AnimationStrings.canMove);
        }
    }

    public float AttackCooldown
    {
        get
        {
            return animator.GetFloat(AnimationStrings.attackCooldown);
        }
        private set
        {
            animator.SetFloat(AnimationStrings.attackCooldown, Mathf.Max(value, 0));
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingDirections = GetComponent<TouchingDirection>();
        animator = GetComponent<Animator>();
        damageable = GetComponent<Damageable>();
    }


    // Update is called once per frame
    void Update()
    {
        bool inMeleeRange = attackZone.detectColliders.Count > 0;
        bool inSpellRange = spellZone.detectedColliders.Count > 0;

        HasTarget = inMeleeRange || inSpellRange;

        animator.SetBool(AnimationStrings.inMeleeRange, inMeleeRange);
        animator.SetBool(AnimationStrings.inSpellRange, inSpellRange);

        if (AttackCooldown > 0)
        {
            AttackCooldown -= Time.deltaTime;
        }


        if (AttackCooldown <= 0 && !canMove)
        {
            if (inSpellRange)
            {
                animator.SetTrigger(AnimationStrings.castTrigger);
                AttackCooldown = 5f; // thời gian hồi spell
            }
            else if (inMeleeRange)
            {
                animator.SetTrigger(AnimationStrings.meleeTrigger);
                AttackCooldown = 1.5f;
            }
        }

        if (!inSpellRange)
        {
            animator.ResetTrigger(AnimationStrings.castTrigger);
        }
        if (!inMeleeRange)
        {
            animator.ResetTrigger(AnimationStrings.meleeTrigger);
        }

        Debug.Log("HasTarget = " + HasTarget);

    }


    private bool hasFlipped = false;

    private void FixedUpdate()
    {
        if (touchingDirections.IsGround && touchingDirections.IsOnWall)
        {
            if (!hasFlipped)
            {
                FlipDirection();
                hasFlipped = true;
            }
        }
        else
        {
            hasFlipped = false;
        }

        if (!damageable.LockVelocity)
        {
            if (canMove)
            {
                Vector2 newVelocity = rb.linearVelocity;
                newVelocity.x = walkSpeed * walkDirectionVector.x;
                rb.linearVelocity = newVelocity;
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocityX, 0, walkStopRate), rb.linearVelocityY);
            }
        }
    }



    private void FlipDirection()
    {
        if (WalkDirection == WalkableDirection.Right)
        {
            WalkDirection = WalkableDirection.Left;
        }
        else if (WalkDirection == WalkableDirection.Left)
        {
            WalkDirection = WalkableDirection.Right;
        }
        else
        {
            Debug.LogError("Current walkable direction is not set to legal values of right or left");
        }
    }

    public void OnHit(int damage, Vector2 knockback)
    {
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocityY + knockback.y);
    }

    public void OnClifDetected()
    {
        if (touchingDirections.IsGround)
        {
            FlipDirection();
        }
    }

    public GameObject SpawnSpell;
    public Transform SpawnPoint;
    public Vector3 spawnOffset = new Vector3(0, 2f, 0);

    public void SpawnLightning()
    {
     if (spellZone.detectedColliders.Count > 0)
    {
        Transform player = spellZone.detectedColliders[0].transform;
        Vector3 spawnPos = new Vector3(player.position.x, player.position.y + 2f, player.position.z);
        Instantiate(SpawnSpell, spawnPos, Quaternion.identity);
    }
        Debug.Log("⚡ Spawn Lightning!");
    }
}
