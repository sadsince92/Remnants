using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    #region Component References
    private PlayerHealth playerHealth;
    private PlayerController playerController;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip swordAttack1Sound;
    [SerializeField] private AudioClip swordAttack2Sound;
    [SerializeField] private AudioClip swordAttack3Sound;
    [SerializeField] private float swordAttackVolume = 1f;
    #endregion

    private void Awake()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
        playerController = GetComponentInParent<PlayerController>();
    }

    public void EndHurt()
    {
        playerHealth.EndHurt();
    }
    public void EnableDashCancel()
    {
        playerController.EnableDashCancel();
    }
    public void BeginAttack2()
    {
        playerController.BeginAttack2();
    }
    public void EndAttack()
    {
        playerController.EndAttack();
    }
    public void EnableAttackHitbox()
    {
        playerController.EnableAttackHitbox();
    }

    public void DisableAttackHitbox()
    {
        playerController.DisableAttackHitbox();
    }

    public void PlayAttack1Sound()
    {
        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(swordAttack1Sound, swordAttackVolume);
        }
    }

    public void PlayAttack2Sound()
    {
        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(swordAttack2Sound, swordAttackVolume);
        }
    }

    public void PlayAttack3Sound()
    {
        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(
                swordAttack3Sound, swordAttackVolume);
        }
    }

}
