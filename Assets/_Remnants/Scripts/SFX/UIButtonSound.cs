using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonSound : MonoBehaviour,
    IPointerEnterHandler, IPointerClickHandler
{
    #region Sound Settings
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    [SerializeField] private float hoverVolume = 0.5f;
    [SerializeField] private float clickVolume = 1f;
    #endregion

    #region Button Events
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(hoverSound, hoverVolume);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(clickSound, clickVolume);
        }
    }
    #endregion
}
