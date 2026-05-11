using UnityEngine;

public class TimedDestroy : MonoBehaviour
{
    public float lifetime = 0.35f;
    public Vector3 startScale = Vector3.one;
    public Vector3 endScale = Vector3.one * 1.8f;
    public SpriteRenderer spriteRenderer;

    private float age;
    private Color startColor = Color.white;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (spriteRenderer != null)
        {
            startColor = spriteRenderer.color;
        }

        transform.localScale = startScale;
    }

    private void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / lifetime);
        transform.localScale = Vector3.Lerp(startScale, endScale, t);

        if (spriteRenderer != null)
        {
            Color color = startColor;
            color.a = 1f - t;
            spriteRenderer.color = color;
        }

        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
