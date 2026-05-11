using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    public Vector2 Move { get; private set; }
    public bool ShootHeld { get; private set; }

    private bool jumpPressed;
    private bool bombPressed;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetMove(Vector2 move)
    {
        Move = Vector2.ClampMagnitude(move, 1f);
    }

    public void ClearInput()
    {
        Move = Vector2.zero;
        ShootHeld = false;
        jumpPressed = false;
        bombPressed = false;
    }

    public void PressJump()
    {
        jumpPressed = true;
    }

    public void SetShootHeld(bool held)
    {
        ShootHeld = held;
    }

    public void PressBomb()
    {
        bombPressed = true;
    }

    public bool ConsumeJumpPressed()
    {
        bool value = jumpPressed;
        jumpPressed = false;
        return value;
    }

    public bool ConsumeBombPressed()
    {
        bool value = bombPressed;
        bombPressed = false;
        return value;
    }
}
