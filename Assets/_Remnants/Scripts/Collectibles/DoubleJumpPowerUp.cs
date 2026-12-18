using UnityEngine;

public class DoubleJumpPowerUp : MonoBehaviour
{
    #region Component References
    [SerializeField] private GameObject collectFXPrefab;
    private AbilityUnlockUI abilityUnlockUI;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip collectibleSound;
    [SerializeField] private float collectibleVolume = 1f;
    #endregion

    private void Start()
    {
        abilityUnlockUI = FindAnyObjectByType<AbilityUnlockUI>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        if (player == null || playerHealth == null || playerHealth.IsDead)
        {
            return;
        }

        player.UnlockDoubleJump();
        playerHealth.IncreaseMaxHealth(20);

        if (abilityUnlockUI != null)
        {
            abilityUnlockUI.ShowNotification();
        }

        GameObject effect = Instantiate(collectFXPrefab, other.transform);
        effect.transform.localPosition = new Vector3(0f, -0.3f, 0f);

        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(collectibleSound, collectibleVolume);
        }

        Destroy(gameObject);
    }
}