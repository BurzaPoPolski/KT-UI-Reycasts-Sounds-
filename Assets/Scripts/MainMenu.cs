using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public event Action PlayRequested;

    [Header("Панели")]
    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] private GameObject _aboutPanel;

    [Header("Кнопки")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _aboutButton;
    [SerializeField] private Button _backFromSettingsButton;
    [SerializeField] private Button _backFromAboutButton;

    private GameObject _previousPanel;

    private void OnEnable()
    {
        _playButton.onClick.AddListener(StartGame);
        _settingsButton.onClick.AddListener(ShowSettings);
        _aboutButton.onClick.AddListener(ShowAbout);
        _backFromSettingsButton.onClick.AddListener(CloseSettings);
        _backFromAboutButton.onClick.AddListener(ShowMainMenu);
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(StartGame);
        _settingsButton.onClick.RemoveListener(ShowSettings);
        _aboutButton.onClick.RemoveListener(ShowAbout);
        _backFromSettingsButton.onClick.RemoveListener(CloseSettings);
        _backFromAboutButton.onClick.RemoveListener(ShowMainMenu);
    }

    public void OpenSettingsFrom(GameObject callerPanel)
    {
        _previousPanel = callerPanel;
        _previousPanel.SetActive(false);
        _settingsPanel.SetActive(true);
    }

    private void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        PlayRequested?.Invoke();
    }

    private void ShowSettings()
    {
        OpenSettingsFrom(_mainMenuPanel);
    }

    private void CloseSettings()
    {
        _settingsPanel.SetActive(false);

        if (_previousPanel != null)
            _previousPanel.SetActive(true);
        else
            _mainMenuPanel.SetActive(true);
    }

    private void ShowAbout()
    {
        _mainMenuPanel.SetActive(false);
        _aboutPanel.SetActive(true);
    }

    private void ShowMainMenu()
    {
        _aboutPanel.SetActive(false);
        _mainMenuPanel.SetActive(true);
    }
}