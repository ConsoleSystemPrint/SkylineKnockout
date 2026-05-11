using UnityEngine;
using UnityEngine.UI;

public class DamagePopup : MonoBehaviour
{
    public Text text;
    public float lifetime = 0.75f;
    public float riseSpeed = 1.5f;

    private float age;
    private Color startColor;

    private void Awake()
    {
        if (text == null)
        {
            text = GetComponent<Text>();
        }

        startColor = text != null ? text.color : Color.white;
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (riseSpeed * Time.deltaTime);

        if (text != null)
        {
            float t = Mathf.Clamp01(age / lifetime);
            Color color = startColor;
            color.a = 1f - t;
            text.color = color;
        }

        if (age >= lifetime)
        {
            Destroy(gameObject);
        }
    }

    public void Show(int damage)
    {
        if (text != null)
        {
            text.text = "-" + damage;
        }
    }
}
