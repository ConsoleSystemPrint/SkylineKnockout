using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class CharacterController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float jumpForce = 13f;
    public float airControl = 0.75f;
    public float groundCheckRadius = 0.18f;
    public LayerMask groundMask;
    public Transform groundCheck;

    [Header("Combat")]
    public WeaponController weapon;
    public float bombKnockback = 13f;
    public float bombRadius = 2.5f;
    public float bombCooldown = 3f;

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private Collider2D groundCollider;
    private Vector2 moveInput;
    private bool jumpQueued;
    private bool shootHeld;
    private bool grounded;
    private float facing = 1f;
    private Vector2 aimDirection = Vector2.right;
    private float nextBombTime;
    private HealthLivesController lives;

    public bool IsGrounded => grounded;
    public float Facing => facing;
    public Vector2 AimDirection => aimDirection.sqrMagnitude > 0.01f ? aimDirection.normalized : new Vector2(facing, 0f);
    public Vector2 MoveInput => moveInput;
    public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        lives = GetComponent<HealthLivesController>();
        if (groundCheck == null)
        {
            GameObject check = new GameObject("Ground Check");
            check.transform.SetParent(transform);
            check.transform.localPosition = new Vector3(0f, -0.58f, 0f);
            groundCheck = check.transform;
        }
    }

    private void Update()
    {
        groundCollider = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundMask);
        grounded = groundCollider != null;

        if (Mathf.Abs(moveInput.x) > 0.05f)
        {
            facing = Mathf.Sign(moveInput.x);
        }
        else if (Mathf.Abs(aimDirection.x) > 0.05f)
        {
            facing = Mathf.Sign(aimDirection.x);
        }

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facing;
        transform.localScale = scale;

        if (shootHeld && weapon != null && (lives == null || lives.IsAlive))
        {
            weapon.TryFire(AimDirection);
        }
    }

    private void FixedUpdate()
    {
        float control = grounded ? 1f : airControl;
        float targetVelocityX = moveInput.x * moveSpeed;
        float velocityX = Mathf.Lerp(body.linearVelocity.x, targetVelocityX, control);
        body.linearVelocity = new Vector2(velocityX, body.linearVelocity.y);

        if (jumpQueued && grounded)
        {
            if (moveInput.y < -0.45f && TryDropThroughGround())
            {
                jumpQueued = false;
                return;
            }

            body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        jumpQueued = false;
    }

    public void SetMoveInput(Vector2 input)
    {
        moveInput = Vector2.ClampMagnitude(input, 1f);
        if (Mathf.Abs(moveInput.x) > 0.05f)
        {
            SetAimDirection(new Vector2(moveInput.x, 0f));
        }
    }

    public void SetAimDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        aimDirection = direction.normalized;
    }

    public void QueueJump()
    {
        jumpQueued = true;
    }

    public void SetShootHeld(bool value)
    {
        shootHeld = value;
    }

    public void TryBomb()
    {
        if (Time.time < nextBombTime || lives != null && !lives.IsAlive)
        {
            return;
        }

        nextBombTime = Time.time + bombCooldown;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, bombRadius);
        foreach (Collider2D hit in hits)
        {
            HealthLivesController target = hit.GetComponentInParent<HealthLivesController>();
            if (target == null || target == lives)
            {
                continue;
            }

            Vector2 direction = (target.transform.position - transform.position).normalized;
            if (direction.sqrMagnitude < 0.01f)
            {
                direction = Vector2.right * facing;
            }

            target.TakeHit(35, direction * bombKnockback, lives != null ? lives.Team : Team.Neutral);
        }
    }

    public void ApplyKnockback(Vector2 impulse)
    {
        body.AddForce(impulse, ForceMode2D.Impulse);
    }

    public void ResetMotion()
    {
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        jumpQueued = false;
        shootHeld = false;
        aimDirection = new Vector2(facing, 0f);
    }


    private bool TryDropThroughGround()
    {
        if (groundCollider == null || bodyCollider == null)
        {
            return false;
        }

        DroppablePlatform droppable = groundCollider.GetComponentInParent<DroppablePlatform>();
        if (droppable == null)
        {
            return false;
        }

        StartCoroutine(TemporarilyIgnorePlatform(groundCollider, droppable.ignoreDuration));
        body.linearVelocity = new Vector2(body.linearVelocity.x, -2f);
        return true;
    }

    private System.Collections.IEnumerator TemporarilyIgnorePlatform(Collider2D platform, float duration)
    {
        Physics2D.IgnoreCollision(bodyCollider, platform, true);
        yield return new WaitForSeconds(duration);
        if (bodyCollider != null && platform != null)
        {
            Physics2D.IgnoreCollision(bodyCollider, platform, false);
        }
    }
}
