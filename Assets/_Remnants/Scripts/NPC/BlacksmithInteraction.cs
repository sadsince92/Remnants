using UnityEngine;
using UnityEngine.InputSystem;

public class BlacksmithInteraction : MonoBehaviour
{
    #region Interaction Settings
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private PlayerController playerController;
    

    #region Sound Settings
    [SerializeField] private AudioClip shopOpenSound;
    [SerializeField, Range(0f, 1f)] private float shopOpenVolume = 1f;
    #endregion

    private bool playerInRange;
    private bool shopOpen;
    #endregion

    private void Start()
    {
        interactionPrompt.SetActive(false);
        shopPanel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (playerInRange && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (shopOpen)
            {
                CloseShop();
            }
            else if (Time.timeScale > 0f &&
                     playerController != null &&
                     playerController.CanInteract)
            {
                OpenShop();
            }
        }
    }

    private void OpenShop()
    {
        shopOpen = true;
        shopPanel.SetActive(true);
        interactionPrompt.SetActive(false);
        Time.timeScale = 0f;

        if (SoundEffectManager.Instance != null && shopOpenSound != null)
        {
            SoundEffectManager.Instance.PlaySound(shopOpenSound, shopOpenVolume);
        }
    }

    public void CloseShop()
    {
        shopOpen = false;
        shopPanel.SetActive(false);
        interactionPrompt.SetActive(playerInRange);
        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactionPrompt.SetActive(!shopOpen);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactionPrompt.SetActive(false);
        }
    }
}