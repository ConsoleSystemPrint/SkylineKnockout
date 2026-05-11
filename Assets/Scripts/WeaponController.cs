using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Transform firePoint;
    public Projectile projectilePrefab;
    public float fireRate = 6f;
    public float projectileSpeed = 13f;
    public float knockback = 8f;
    public int damage = 18;
    public GameObject muzzleFlashPrefab;

    private float nextFireTime;
    private HealthLivesController owner;

    private void Awake()
    {
        owner = GetComponentInParent<HealthLivesController>();
        if (firePoint == null)
        {
            GameObject point = new GameObject("Fire Point");
            point.transform.SetParent(transform);
            point.transform.localPosition = new Vector3(0.7f, 0.08f, 0f);
            firePoint = point.transform;
        }
    }

    public void TryFire(Vector2 direction)
    {
        if (projectilePrefab == null || Time.time < nextFireTime)
        {
            return;
        }

        if (direction.sqrMagnitude < 0.01f)
        {
            direction = Vector2.right;
        }

        direction.Normalize();
        nextFireTime = Time.time + 1f / fireRate;

        Projectile projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        projectile.Initialize(direction, projectileSpeed, knockback, damage, owner != null ? owner.Team : Team.Neutral);

        if (muzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, firePoint.position, Quaternion.identity);
            flash.transform.right = direction;
        }
    }
}
