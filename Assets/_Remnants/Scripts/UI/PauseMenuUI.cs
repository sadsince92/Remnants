using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuUI : MonoBehaviour
{
    #region Component References
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;
    #endregion

    #region Scene Settings
    [SerializeField] private string mainMenuSceneName;
    #endregion

    #region Pause Settings
    private bool isPaused = false;
    #endregion

    #region Sound Settings
    [SerializeField] private AudioClip pauseSound;
    [SerializeField] private float pauseVolume = 1f;
    #endregion

    #region Music Settings
    [SerializeField] private AudioSource gameplayMusic;
    [SerializeField] private float pausedMusicMultiplier = 0.5f;

    private float originalMusicVolume;
    #endregion

    private void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

        if (gameplayMusic != null)
        {
            originalMusicVolume = gameplayMusic.volume;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;

        if (SoundEffectManager.Instance != null)
        {
            SoundEffectManager.Instance.PlaySound(pauseSound, pauseVolume);
        }

        if (gameplayMusic != null)
        {
            gameplayMusic.volume = originalMusicVolume * pausedMusicMultiplier;
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);
        Time.timeScale = 1f;

        if (gameplayMusic != null)
        {
            gameplayMusic.volume = originalMusicVolume;
        }
    }

    public void OpenOptions()
    {
        pausePanel.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScreen");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}