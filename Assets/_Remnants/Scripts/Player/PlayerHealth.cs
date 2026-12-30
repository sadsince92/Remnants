using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    #region Health Settings
    [SerializeField] private int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;
    public bool IsDead => isDead;
    #endregion

    #region Invincibility Settings
    [SerializeField] private float invincibilityDuration = 1f;
    [SerializeField] private float flashInterval = 0.1f;
    private float invincibilityTimer;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private float hurtVolume = 1f;
    #endregion

    #region Component References
    [SerializeField] private HealthBarUI healthBarUI;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private PlayerController playerController;
    #endregion

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        healthBarUI.UpdateHealthBar(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (invincibilityTimer > 0f)
        {
            invincibilityTimer -= Time.deltaTime;

            spriteRenderer.enabled =
                Mathf.FloorToInt(invincibilityTimer / flashInterval) % 2 == 0;
        }
        else
        {
            spriteRenderer.enabled = true;
        }
    }

    /* private void Update()
    {
        // Press H to take 20 damage
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(20);
        }

        // Press J to heal 20 health
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            Heal(20);
        }
    } */

    public void TakeDamage(int damage, Vector2 damageSourcePosition)
    {
        if (isDead || invincibilityTimer > 0f)
        {
            return;
        }

        bool blocked = playerController.CanBlockDamage(damageSourcePosition);

        // A successful block reduces damage by half.
        if (blocked)
        {
            damage = Mathf.CeilToInt(damage * 0.5f);
        }

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        healthBarUI.UpdateHealthBar(currentHealth, maxHealth);

        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(hurtSound, hurtVolume);
        }

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        invincibilityTimer = invincibilityDuration;

        // Blocked hits still grant invincibility, but do not play Hurt.
        if (!blocked)
        {
            animator.SetBool("isHurt", true);
            animator.SetTrigger("Hurt");
        }

        playerController.ApplyKnockback(damageSourcePosition, blocked);
    }

    private void Die()
    {
        isDead = true;

        invincibilityTimer = 0f;
        spriteRenderer.enabled = true;

        playerController.HandleDeath();

        animator.SetBool("isHurt", false);
        animator.ResetTrigger("Hurt");

        animator.SetBool("isDead", true);
        animator.SetTrigger("death");
    }

    public void Heal(int amount)
    {
        if (isDead)
        {
            return;
        }
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        healthBarUI.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void IncreaseMaxHealth(int amount)
    {
        if (isDead)
        {
            return;
        }

        maxHealth += amount;
        currentHealth += amount;
        healthBarUI.UpdateHealthBar(currentHealth, maxHealth);
    }

    public void EndHurt()
    {
        animator.SetBool("isHurt", false);
    }
}