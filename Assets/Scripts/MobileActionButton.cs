using UnityEngine;
using UnityEngine.EventSystems;

public enum MobileAction
{
    Jump,
    Shoot,
    Bomb
}

public class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public MobileAction action;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (MobileControls.Instance == null)
        {
            return;
        }

        if (action == MobileAction.Jump)
        {
            MobileControls.Instance.PressJump();
        }
        else if (action == MobileAction.Shoot)
        {
            MobileControls.Instance.SetShootHeld(true);
        }
        else if (action == MobileAction.Bomb)
        {
            MobileControls.Instance.PressBomb();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (MobileControls.Instance != null && action == MobileAction.Shoot)
        {
            MobileControls.Instance.SetShootHeld(false);
        }
    }
}
