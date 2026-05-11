using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    public float radius = 70f;

    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (MobileControls.Instance == null)
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 localPoint);
        Vector2 value = Vector2.ClampMagnitude(localPoint / radius, 1f);
        MobileControls.Instance.SetMove(value);
        if (handle != null)
        {
            handle.anchoredPosition = value * radius;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (MobileControls.Instance != null)
        {
            MobileControls.Instance.SetMove(Vector2.zero);
        }

        if (handle != null)
        {
            handle.anchoredPosition = Vector2.zero;
        }
    }
}
