using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("Связи")]
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private AudioSource _musicSource;

    [Header("Панели")]
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _hudPanel;

    [Header("Кнопки")]
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;

    private void Awake()
    {
        _musicSource.ignoreListenerPause = true;
    }

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(PauseGame);
        _resumeButton.onClick.AddListener(ResumeGame);
        _settingsButton.onClick.AddListener(OpenSettings);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(PauseGame);
        _resumeButton.onClick.RemoveListener(ResumeGame);
        _settingsButton.onClick.RemoveListener(OpenSettings);
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;

        _hudPanel.SetActive(false);
        _pausePanel.SetActive(true);
    }

    private void ResumeGame()
    {
        _pausePanel.SetActive(false);
        _hudPanel.SetActive(true);

        AudioListener.pause = false;
        Time.timeScale = 1f;
    }

    private void OpenSettings()
    {
        _mainMenu.OpenSettingsFrom(_pausePanel);
    }
}