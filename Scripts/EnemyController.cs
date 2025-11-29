using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float walkStopRate = 0.05f;
    public DectectionZone AttackZone;
    public DectectionZone CiffZone;
    Rigidbody2D rb;
    Animator animator;
    TouchingDirection touchingDirection;
    Damageable damageable;

    public enum WalkableDirection { Right, Left }
    private WalkableDirection _walkDirection;
    public Vector2 walkableDirectionVector = Vector2.right;
    public WalkableDirection WalkDirection
    {
        get
        {
            return _walkDirection;
        }
        set
        {
            if (_walkDirection != value)
            {
                gameObject.transform.localScale = new Vector2(gameObject.transform.localScale.x * -1, gameObject.transform.localScale.y);
                if (value == WalkableDirection.Right)
                {
                    walkableDirectionVector = Vector2.right;
                }
                else if (value == WalkableDirection.Left)
                {
                    walkableDirectionVector = Vector2.left;
                }
            }
            _walkDirection = value;
        }
    }

    private bool _hasTarget = false;
    public bool HasTarget
    {
        get
        {
            return _hasTarget;
        }
        private set
        {
            _hasTarget = value;
            animator.SetBool("hasTarget", value);
        }
    }

    public bool CanMove
    {
        get
        {
            return animator.GetBool("canMove");
        }
        private set
        {
            _hasTarget = value;
            animator.SetBool("hasTarget", value);
        }
    }

    public float AttackCoolDown
    {
        get
        {
            return animator.GetFloat("attackCoolDown");
        }
        private set
        {
            animator.SetFloat("attackCoolDown", Mathf.Max(value, 0));
        }
    }

    public float chaseSpeed = 2f;
    private Transform playerTarget;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingDirection = GetComponent<TouchingDirection>();
        damageable = GetComponent<Damageable>();
    }

    private void OnEnable()
    {
        damageable.damagableHit.AddListener(OnHit);
    }

    private void OnDisable()
    {
        damageable.damagableHit.RemoveListener(OnHit);
    }


    void Update()
    {
        if (AttackZone.detectColliders.Count > 0)
        {
            HasTarget = true;
            playerTarget = AttackZone.detectColliders[0].transform; 
        }
        else
        {
            HasTarget = false;
            playerTarget = null;
        }

        if (AttackCoolDown > 0)
        {
            AttackCoolDown -= Time.deltaTime;
        }

        if (HasTarget)
        {
            FacePlayer();
        }
    }


    private void FixedUpdate()
    {
        if (touchingDirection.IsGround && touchingDirection.IsOnWall && !damageable.IsHit)
        {
            FlipDirection();
        }
        if (!damageable.IsHit)
        {
            if (CanMove && touchingDirection.IsGround)
            {
                rb.linearVelocity = new Vector2(walkSpeed * walkableDirectionVector.x, rb.linearVelocity.y);
            }
            else
            {
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, walkStopRate), rb.linearVelocity.y);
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
            Debug.LogError("eer");
        }
    }

    public void OnHit(int damage, Vector2 knockback)
    {
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocity.y + knockback.y);
    }

    public void OnClifDetected()
    {
        if (touchingDirection.IsGround)
        {
            FlipDirection();
        }
    }

    // --- New Functions ---
    private void FacePlayer()
    {
        if (playerTarget == null) return;

        if (playerTarget.position.x > transform.position.x && WalkDirection != WalkableDirection.Right)
            WalkDirection = WalkableDirection.Right;
        else if (playerTarget.position.x < transform.position.x && WalkDirection != WalkableDirection.Left)
            WalkDirection = WalkableDirection.Left;
    }

}
