using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    #region Health Settings
    [SerializeField] private int maxHealth = 40;
    private int currentHealth;
    public bool IsDead => currentHealth <= 0;
    #endregion

    #region Death Settings
    [SerializeField] private float deathAnimationDuration = 0f;
    [SerializeField] private float deathFadeDuration = 0.5f;
    [SerializeField] private bool fallOnDeath = false;
    [SerializeField] private float deathGravityScale = 2f;
    [SerializeField] private Collider2D terrainCollider;
    #endregion

    #region Component References
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private float hurtVolume = 1f;
    #endregion


    private void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }


    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);

        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(hurtSound, hurtVolume);
        }

        anim.SetTrigger("hurt");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        StartCoroutine(DeathFade());
    }

    private IEnumerator DeathFade()
    {
        // Disable colliders so the enemy can no longer interact
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        // Customize each enemy's death behaviour
        anim.SetBool("isDead", true);

        if (fallOnDeath && rb != null && terrainCollider != null)
        {
            terrainCollider.enabled = true;
            rb.gravityScale = deathGravityScale;
        }

        if (deathAnimationDuration > 0f)
        {
            yield return new WaitForSeconds(deathAnimationDuration);
        }
        if (fallOnDeath && rb != null && terrainCollider != null)
        {
            while (!terrainCollider.IsTouchingLayers(LayerMask.GetMask("Ground")))
            {
                yield return new WaitForFixedUpdate();
            }

            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        float elapsed = 0f;
        Color originalColor = spriteRenderer.color;

        while (elapsed < deathFadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, elapsed / deathFadeDuration);

            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}
