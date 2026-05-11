using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    public float lifetime = 2.5f;
    public GameObject hitEffectPrefab;
    public DamagePopup damagePopupPrefab;

    private Team ownerTeam;
    private float knockback;
    private int damage;
    private Vector2 direction;
    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    public void Initialize(Vector2 fireDirection, float speed, float hitKnockback, int hitDamage, Team team)
    {
        direction = fireDirection.normalized;
        knockback = hitKnockback;
        damage = hitDamage;
        ownerTeam = team;
        body.linearVelocity = direction * speed;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HealthLivesController target = other.GetComponentInParent<HealthLivesController>();
        if (target != null)
        {
            if (target.Team == ownerTeam)
            {
                return;
            }

            Vector2 impulse = direction * knockback + Vector2.up * (knockback * 0.25f);
            target.TakeHit(damage, impulse, ownerTeam);
            SpawnHitFeedback(target.transform.position);
            Destroy(gameObject);
            return;
        }

        if (!other.isTrigger)
        {
            SpawnHitFeedback(transform.position);
            Destroy(gameObject);
        }
    }

    private void SpawnHitFeedback(Vector3 position)
    {
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, position, Quaternion.identity);
        }

        if (damagePopupPrefab != null && damage > 0)
        {
            DamagePopup popup = Instantiate(damagePopupPrefab, position + Vector3.up * 0.85f, Quaternion.identity);
            popup.Show(damage);
        }
    }
}
