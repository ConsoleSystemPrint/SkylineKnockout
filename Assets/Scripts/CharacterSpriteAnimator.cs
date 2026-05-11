using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterSpriteAnimator : MonoBehaviour
{
    public CharacterController2D controller;
    public HealthLivesController health;
    public SpriteRenderer spriteRenderer;
    public Sprite idleSprite;
    public Sprite jumpSprite;
    public Sprite hurtSprite;
    public Sprite[] walkSprites;
    public float walkFps = 14f;
    public float hurtDuration = 0.25f;
    public float walkBobAmount = 0.07f;
    public float walkTiltAmount = 4f;
    public float jumpTiltAmount = 7f;

    private int lastHealth;
    private float hurtUntil;
    private Vector3 baseLocalPosition;
    private Vector3 baseLocalScale;
    private Quaternion baseLocalRotation;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (controller == null)
        {
            controller = GetComponentInParent<CharacterController2D>();
        }

        if (health == null)
        {
            health = GetComponentInParent<HealthLivesController>();
        }

        if (health != null)
        {
            lastHealth = health.CurrentHealth;
        }

        baseLocalPosition = transform.localPosition;
        baseLocalScale = transform.localScale;
        baseLocalRotation = transform.localRotation;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            lastHealth = health.CurrentHealth;
            health.HealthChanged += HandleHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.HealthChanged -= HandleHealthChanged;
        }
    }

    private void Update()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        transform.localPosition = baseLocalPosition;
        transform.localScale = baseLocalScale;
        transform.localRotation = baseLocalRotation;
        spriteRenderer.color = Color.white;

        if (Time.time < hurtUntil && hurtSprite != null)
        {
            spriteRenderer.sprite = hurtSprite;
            float pulse = Mathf.PingPong(Time.time * 18f, 1f);
            spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.35f, 0.35f, 1f), pulse);
            transform.localScale = new Vector3(baseLocalScale.x * 1.08f, baseLocalScale.y * 0.92f, baseLocalScale.z);
            return;
        }

        bool airborne = controller != null && !controller.IsGrounded && Mathf.Abs(controller.Velocity.y) > 0.75f;
        if (airborne && jumpSprite != null)
        {
            spriteRenderer.sprite = jumpSprite;
            transform.localRotation = Quaternion.Euler(0f, 0f, -controller.Facing * jumpTiltAmount);
            return;
        }

        bool walking = controller != null && (Mathf.Abs(controller.MoveInput.x) > 0.2f || Mathf.Abs(controller.Velocity.x) > 0.35f);
        if (walking && walkSprites != null && walkSprites.Length > 0)
        {
            int frame = Mathf.FloorToInt(Time.time * walkFps) % walkSprites.Length;
            if (walkSprites[frame] != null)
            {
                spriteRenderer.sprite = walkSprites[frame];
                float phase = Time.time * walkFps;
                float bob = Mathf.Abs(Mathf.Sin(phase)) * walkBobAmount;
                transform.localPosition = baseLocalPosition + new Vector3(0f, bob, 0f);
                transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase) * walkTiltAmount);
                return;
            }
        }

        if (idleSprite != null)
        {
            spriteRenderer.sprite = idleSprite;
        }
    }

    private void HandleHealthChanged(HealthLivesController who, int current, int max)
    {
        if (current < lastHealth && current > 0)
        {
            hurtUntil = Time.time + hurtDuration;
        }

        lastHealth = current;
    }
}
