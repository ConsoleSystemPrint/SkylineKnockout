using UnityEngine;

[RequireComponent(typeof(CharacterController2D))]
public class BotController : MonoBehaviour
{
    public Transform target;
    public float preferredRange = 4f;
    public float minimumRange = 1.4f;
    public float shootRange = 8f;
    public float jumpHeightDifference = 0.7f;
    public float decisionInterval = 0.15f;
    public float aimVerticalMultiplier = 0.55f;
    public LayerMask groundMask;

    private CharacterController2D character;
    private HealthLivesController lives;
    private float nextDecisionTime;
    private float moveX;
    private bool shoot;

    private void Awake()
    {
        character = GetComponent<CharacterController2D>();
        lives = GetComponent<HealthLivesController>();
    }

    private void Update()
    {
        if (target == null || lives != null && !lives.IsAlive)
        {
            character.SetMoveInput(Vector2.zero);
            character.SetShootHeld(false);
            return;
        }

        if (Time.time >= nextDecisionTime)
        {
            nextDecisionTime = Time.time + decisionInterval;
            Think();
        }

        character.SetMoveInput(new Vector2(moveX, 0f));
        character.SetShootHeld(shoot);
    }

    private void Think()
    {
        Vector2 toTarget = target.position - transform.position;
        float distanceX = Mathf.Abs(toTarget.x);
        float directionToTarget = Mathf.Sign(toTarget.x == 0f ? character.Facing : toTarget.x);
        Vector2 aim = new Vector2(toTarget.x, toTarget.y * aimVerticalMultiplier);
        if (aim.sqrMagnitude > 0.05f)
        {
            character.SetAimDirection(aim);
        }

        bool edgeAhead = !Physics2D.Raycast((Vector2)transform.position + new Vector2(directionToTarget * 0.65f, -0.2f), Vector2.down, 1.65f, groundMask);
        bool obstacleAhead = Physics2D.Raycast((Vector2)transform.position + new Vector2(directionToTarget * 0.55f, -0.1f), Vector2.right * directionToTarget, 0.55f, groundMask);
        bool targetIsLower = toTarget.y < -0.45f;

        if (edgeAhead && character.IsGrounded && !targetIsLower)
        {
            moveX = -directionToTarget;
        }
        else if (distanceX > preferredRange || Mathf.Abs(toTarget.y) > jumpHeightDifference * 1.35f)
        {
            moveX = directionToTarget;
        }
        else if (distanceX < minimumRange)
        {
            moveX = -directionToTarget;
        }
        else
        {
            moveX = 0f;
        }

        if (character.IsGrounded && (obstacleAhead || toTarget.y > jumpHeightDifference))
        {
            character.QueueJump();
        }

        bool canSeeTarget = !Physics2D.Linecast(transform.position, target.position, groundMask);
        shoot = canSeeTarget && toTarget.magnitude <= shootRange && Mathf.Abs(toTarget.x) > 0.35f;
    }
}
