using NUnit.Framework;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float airWalkSpeed = 3f;
    public float jumpInput = 7f;

    private int maxJump = 2;
    private int jumpRemaining;

    private Vector2 moveInput;
    private TouchingDirection touchingDirection;

    public float CurrentMoveInput
    {
        get
        {
            if (!CanMove)
            {
                return 0f;
            }

            if (IsMoving && !touchingDirection.IsOnWall)
            {
                if (touchingDirection.IsGround)
                {
                    return IsRunning ? runSpeed : walkSpeed;
                }
                else
                {
                    return airWalkSpeed;
                }
            }
            else
            {
                // Nếu không di chuyển hoặc bị chặn
                return 0f;
            }
        }
    }

    [SerializeField] private bool _isMoving = false;
    public bool IsMoving
    {
        get => _isMoving;
        private set
        {
            _isMoving = value;
            animator.SetBool("isMoving", value);
        }
    }

    [SerializeField] private bool _isRunning = false;
    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            _isRunning = value;
            animator.SetBool("isRunning", value);
        }
    }

    public bool _isFacingRight = true;
    public bool IsFacingRight
    {
        get => _isFacingRight;
        private set
        {
            if (_isFacingRight != value)
            {
                transform.localScale *= new Vector2(-1, 1); // Flip character
            }
            _isFacingRight = value;
        }
    }

    public bool CanMove => animator.GetBool("canMove");
    private bool IsAlive => animator.GetBool("isAlive");

    private Rigidbody2D rb;
    private Animator animator;
    private Damageable damageable;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        touchingDirection = GetComponent<TouchingDirection>();
        damageable = GetComponent<Damageable>();
        jumpRemaining = maxJump; // khởi tạo có thể nhảy đủ 2 lần
    }

    private void FixedUpdate()
    {
        if (!damageable.IsHit)
            rb.linearVelocity = new Vector2(moveInput.x * CurrentMoveInput, rb.linearVelocity.y);

        animator.SetFloat("yVelocity", rb.linearVelocity.y);

        if (touchingDirection.IsGround)
            jumpRemaining = maxJump;
    }

    private void OnEnable()
    {
        damageable.damagableHit.AddListener(OnHit);
    }

    private void OnDisable()
    {
        damageable.damagableHit.RemoveListener(OnHit);
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();

        if (IsAlive)
        {
            IsMoving = moveInput != Vector2.zero;
            SetFacingDirection(moveInput);
        }
        else
        {
            IsMoving = false;
        }
    }

    private void SetFacingDirection(Vector2 moveInput)
    {
        if (moveInput.x > 0 && !IsFacingRight)
        {
            IsFacingRight = true; // right
        }
        else if (moveInput.x < 0 && IsFacingRight)
        {
            IsFacingRight = false; // left
        }
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsRunning = true;
        }
        else if (context.canceled)
        {
            IsRunning = false;
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (!IsAlive || !CanMove)
            return;

        // Khi bắt đầu nhảy
        if (context.started && jumpRemaining > 0)
        {
            animator.SetTrigger("jump");
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpInput);
            jumpRemaining--; // trừ 1 lần nhảy
        }

        // Light tap
        if (context.canceled && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            jumpRemaining--; // trừ 1 lần nhảy
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            animator.SetTrigger("attack");
        }
    }

    public void OnBow(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            animator.SetTrigger("rangedAttack");
        }
    }

    public void OnHit(int damage, Vector2 knockback)
    {
        rb.linearVelocity = new Vector2(knockback.x, rb.linearVelocity.y + knockback.y);
    }

    public IEnumerator ActivateInvisibility(float duration)
    {
        SpriteRenderer[] renderers = GetComponentsInChildren<SpriteRenderer>();
        int originalLayer = gameObject.layer;

        // Hiệu ứng fade-out
        float fadeDuration = 0.5f; // thời gian fade mờ (0.5s)
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(1f, 0.2f, t / fadeDuration);
            foreach (SpriteRenderer r in renderers)
            {
                Color c = r.color;
                c.a = alpha;
                r.color = c;
            }
            yield return null;
        }

        // Đặt alpha thấp nhất (gần như tàng hình)
        foreach (SpriteRenderer r in renderers)
        {
            Color c = r.color;
            c.a = 0.2f;
            r.color = c;
        }

        // Đổi layer để enemy không detect
        gameObject.layer = LayerMask.NameToLayer("Invisible");

        Debug.Log("🧪 Player invisible for " + duration + " seconds.");

        yield return new WaitForSeconds(duration);

        // Fade-in lại
        for (float t = 0; t < fadeDuration; t += Time.deltaTime)
        {
            float alpha = Mathf.Lerp(0.2f, 1f, t / fadeDuration);
            foreach (SpriteRenderer r in renderers)
            {
                Color c = r.color;
                c.a = alpha;
                r.color = c;
            }
            yield return null;
        }

        // Trả layer về ban đầu
        gameObject.layer = originalLayer;

        Debug.Log("✨ Invisibility ended.");
    }
}
