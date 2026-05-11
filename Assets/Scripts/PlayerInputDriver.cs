using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController2D))]
public class PlayerInputDriver : MonoBehaviour
{
    private CharacterController2D character;

    private void Awake()
    {
        character = GetComponent<CharacterController2D>();
    }

    private void Update()
    {
        Vector2 move = Vector2.zero;
        bool mobileShootHeld = false;

        if (MobileControls.Instance != null)
        {
            move = MobileControls.Instance.Move;
            mobileShootHeld = MobileControls.Instance.ShootHeld;
            if (MobileControls.Instance.ConsumeJumpPressed())
            {
                character.QueueJump();
            }

            if (MobileControls.Instance.ConsumeBombPressed())
            {
                character.TryBomb();
            }
        }

        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        float keyboardX = 0f;
        float keyboardY = 0f;
        bool keyboardShootHeld = false;

        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) keyboardX -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) keyboardX += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) keyboardY -= 1f;
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame) character.QueueJump();
            if (keyboard.leftShiftKey.wasPressedThisFrame || keyboard.bKey.wasPressedThisFrame) character.TryBomb();
            keyboardShootHeld = keyboard.enterKey.isPressed;
        }

        if (mouse != null)
        {
            keyboardShootHeld = keyboardShootHeld || mouse.leftButton.isPressed;
        }

        if (Mathf.Abs(keyboardX) > Mathf.Abs(move.x))
        {
            move.x = keyboardX;
        }

        if (Mathf.Abs(keyboardY) > Mathf.Abs(move.y))
        {
            move.y = keyboardY;
        }

        character.SetMoveInput(move);
        character.SetShootHeld(mobileShootHeld || keyboardShootHeld);
    }
}
