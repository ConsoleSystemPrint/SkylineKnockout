using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CharacterController2D))]
public class HealthLivesController : MonoBehaviour
{
    public Team Team = Team.Neutral;
    public int maxLives = 3;
    public int maxHealth = 100;
    public float fallDeathY = -7f;
    public float respawnDelay = 0.75f;
    public float invulnerableAfterRespawn = 1f;

    private CharacterController2D character;
    private Renderer[] renderers;
    private Collider2D[] colliders;
    private Rigidbody2D body;
    private int currentLives;
    private int currentHealth;
    private bool isAlive = true;
    private float invulnerableUntil;
    private Vector3 spawnPosition;
    private GameManager gameManager;

    public event Action<HealthLivesController, int> LivesChanged;
    public event Action<HealthLivesController, int, int> HealthChanged;
    public event Action<HealthLivesController> Eliminated;

    public int CurrentLives => currentLives;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsAlive => isAlive;

    private void Awake()
    {
        character = GetComponent<CharacterController2D>();
        body = GetComponent<Rigidbody2D>();
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider2D>();
        currentLives = maxLives;
        currentHealth = maxHealth;
        spawnPosition = transform.position;
    }

    private void Update()
    {
        if (isAlive && transform.position.y < fallDeathY)
        {
            LoseLife();
        }
    }

    public void Configure(GameManager manager, Vector3 spawn)
    {
        gameManager = manager;
        spawnPosition = spawn;
    }

    public void ResetMatch(Vector3 spawn)
    {
        StopAllCoroutines();
        spawnPosition = spawn;
        currentLives = maxLives;
        currentHealth = maxHealth;
        isAlive = true;
        gameObject.SetActive(true);
        SetVisible(true);
        RespawnNow();
        LivesChanged?.Invoke(this, currentLives);
        HealthChanged?.Invoke(this, currentHealth, maxHealth);
    }

    public void ResetForLevel(Vector3 spawn, bool resetLives)
    {
        StopAllCoroutines();
        spawnPosition = spawn;
        if (resetLives)
        {
            currentLives = maxLives;
        }

        currentHealth = maxHealth;
        isAlive = true;
        gameObject.SetActive(true);
        SetVisible(true);
        RespawnNow();
        LivesChanged?.Invoke(this, currentLives);
        HealthChanged?.Invoke(this, currentHealth, maxHealth);
    }


    public void TakeHit(int damage, Vector2 knockback, Team sourceTeam)
    {
        if (!isAlive || Time.time < invulnerableUntil || sourceTeam == Team)
        {
            return;
        }

        if (damage > 0)
        {
            currentHealth = Mathf.Max(0, currentHealth - damage);
            HealthChanged?.Invoke(this, currentHealth, maxHealth);
        }

        character.ApplyKnockback(knockback);

        if (currentHealth <= 0)
        {
            LoseLife();
        }
    }

    public void LoseLife()
    {
        if (!isAlive)
        {
            return;
        }

        currentLives = Mathf.Max(0, currentLives - 1);
        currentHealth = maxHealth;
        LivesChanged?.Invoke(this, currentLives);
        HealthChanged?.Invoke(this, currentHealth, maxHealth);

        if (currentLives <= 0)
        {
            isAlive = false;
            character.ResetMotion();
            SetVisible(false);
            Eliminated?.Invoke(this);
            return;
        }

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isAlive = false;
        character.ResetMotion();
        SetVisible(false);
        yield return new WaitForSeconds(respawnDelay);
        RespawnNow();
    }

    public void ContinueWithLives(Vector3 spawn, int livesToSet)
    {
        StopAllCoroutines();
        spawnPosition = spawn;
        currentLives = Mathf.Max(1, livesToSet);
        currentHealth = maxHealth;
        gameObject.SetActive(true);
        SetVisible(true);
        RespawnNow();
        LivesChanged?.Invoke(this, currentLives);
        HealthChanged?.Invoke(this, currentHealth, maxHealth);
    }

    private void RespawnNow()
    {
        transform.position = spawnPosition;
        currentHealth = maxHealth;
        HealthChanged?.Invoke(this, currentHealth, maxHealth);
        character.ResetMotion();
        isAlive = true;
        invulnerableUntil = Time.time + invulnerableAfterRespawn;
        SetVisible(true);
    }

    private void SetVisible(bool visible)
    {
        foreach (Renderer renderer in renderers)
        {
            if (renderer != null)
            {
                renderer.enabled = visible;
            }
        }

        foreach (Collider2D collider in colliders)
        {
            if (collider != null)
            {
                collider.enabled = visible;
            }
        }

        if (body != null)
        {
            body.simulated = visible;
        }
    }
}
