using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundEffectManager : MonoBehaviour
{
    #region Singleton
    public static SoundEffectManager Instance { get; private set; }
    #endregion

    #region Component References
    private AudioSource audioSource;
    #endregion

    #region Initialization
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
    }
    #endregion

    #region Sound Effects
    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        audioSource.PlayOneShot(clip, volume);
    }
    #endregion
}
