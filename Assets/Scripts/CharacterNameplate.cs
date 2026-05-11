using UnityEngine;

[RequireComponent(typeof(TextMesh))]
public class CharacterNameplate : MonoBehaviour
{
    public Vector3 localOffset = new Vector3(0f, 1.05f, 0f);

    private TextMesh label;
    private Vector3 baseScale;

    private void Awake()
    {
        label = GetComponent<TextMesh>();
        baseScale = transform.localScale;
    }

    private void LateUpdate()
    {
        transform.localPosition = localOffset;
        transform.localRotation = Quaternion.identity;

        float parentSign = transform.parent != null && transform.parent.lossyScale.x < 0f ? -1f : 1f;
        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * parentSign, baseScale.y, baseScale.z);

        if (label != null)
        {
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
        }
    }
}
