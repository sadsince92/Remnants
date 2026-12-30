using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BlacksmithShop : MonoBehaviour
{
    #region Component References
    [SerializeField] private PlayerController playerController;
    [SerializeField] private DreamShardCounterUI dreamShardCounter;
    [SerializeField] private TextMeshProUGUI dustGlowCostText;
    [SerializeField] private Button dustGlowButton;
    [SerializeField] private GameObject dustGlowCostIcon;
    #endregion

    #region Upgrade Costs
    [SerializeField, Min(0)] private int dustGlowCost = 3;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip purchaseSound;
    [SerializeField, Range(0f, 1f)] private float purchaseVolume = 0.5f;
    #endregion

    private void OnEnable()
    {
        UpdateShopUI();
    }

    private void UpdateShopUI()
    {
        bool purchased = playerController.HasDustGlow;

        dustGlowButton.interactable = !purchased;
        dustGlowCostIcon.SetActive(!purchased);

        dustGlowCostText.text = purchased ? "Owned" : "x" + dustGlowCost;
    }

    public void PurchaseDustGlow()
    {
        if (playerController.HasDustGlow)
        {
            return;
        }

        if (dreamShardCounter.SpendDreamShards(dustGlowCost))
        {
            playerController.UnlockDustGlow();
            UpdateShopUI();

            if (SoundEffectManager.Instance != null && purchaseSound != null)
            {
                SoundEffectManager.Instance.PlaySound(purchaseSound, purchaseVolume);
            }
        }
    }
}
