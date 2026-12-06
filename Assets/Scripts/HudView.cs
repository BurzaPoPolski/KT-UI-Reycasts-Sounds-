using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudView : MonoBehaviour
{
    [Header("Связи")]
    [SerializeField] private ShootingRange _shootingRange;
    [SerializeField] private MainMenu _mainMenu;

    [Header("Панели")]
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private GameObject _resultsPanel;

    [Header("Элементы HUD")]
    [SerializeField] private TMP_Text _scoreLabel;
    [SerializeField] private Image _timeFillImage;

    [Header("Элементы итогов")]
    [SerializeField] private TMP_Text _finalScoreLabel;
    [SerializeField] private TMP_Text _accuracyLabel;

    private void OnEnable()
    {
        _mainMenu.PlayRequested += ShowHud;
        _shootingRange.ScoreChanged += UpdateScore;
        _shootingRange.TimeRatioChanged += UpdateTimeBar;
        _shootingRange.RoundFinished += ShowResults;
    }

    private void OnDisable()
    {
        _mainMenu.PlayRequested -= ShowHud;
        _shootingRange.ScoreChanged -= UpdateScore;
        _shootingRange.TimeRatioChanged -= UpdateTimeBar;
        _shootingRange.RoundFinished -= ShowResults;
    }

    private void ShowHud()
    {
        _resultsPanel.SetActive(false);
        _hudPanel.SetActive(true);
    }

    private void UpdateScore(int scoreCount)
    {
        _scoreLabel.text = $"Счёт: {scoreCount}";
    }

    private void UpdateTimeBar(float ratio)
    {
        _timeFillImage.fillAmount = ratio;
    }

    private void ShowResults(int finalScoreCount, float accuracyPercent)
    {
        _hudPanel.SetActive(false);
        _resultsPanel.SetActive(true);

        _finalScoreLabel.text = $"Итоговый счёт: {finalScoreCount}";
        _accuracyLabel.text = $"Точность: {accuracyPercent:F0}%";
    }
}