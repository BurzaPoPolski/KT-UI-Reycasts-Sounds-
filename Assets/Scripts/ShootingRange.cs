using System;
using System.Collections;
using UnityEngine;

public class ShootingRange : MonoBehaviour
{
    public event Action<int> ScoreChanged;
    public event Action<float> TimeRatioChanged;
    public event Action<int, float> RoundFinished;

    [Header("Связи")]
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private Shooter _shooter;
    [SerializeField] private TargetSpawnZone _spawnZone;

    [Header("Настройки раунда")]
    [SerializeField] private float _roundDuration = 30f;
    [SerializeField] private int _pointsPerHit = 10;

    private int _scoreCount;
    private int _shotCount;
    private int _hitCount;
    private bool _isRoundActive;
    private Coroutine _timerRoutine;

    private void OnEnable()
    {
        _mainMenu.PlayRequested += StartRound;
        _shooter.ShotFired += RegisterShot;
        _spawnZone.TargetHit += RegisterHit;
    }

    private void OnDisable()
    {
        _mainMenu.PlayRequested -= StartRound;
        _shooter.ShotFired -= RegisterShot;
        _spawnZone.TargetHit -= RegisterHit;
        StopTimerRoutine();
    }

    public void StartRound()
    {
        StopTimerRoutine();

        _scoreCount = 0;
        _shotCount = 0;
        _hitCount = 0;
        _isRoundActive = true;

        ScoreChanged?.Invoke(_scoreCount);
        TimeRatioChanged?.Invoke(1f);

        _shooter.EnableShooting();
        _spawnZone.StartZone();

        _timerRoutine = StartCoroutine(RoundTimerRoutine());
    }

    private void RegisterShot()
    {
        if (_isRoundActive)
            _shotCount++;
    }

    private void RegisterHit()
    {
        if (_isRoundActive == false)
            return;

        _hitCount++;
        _scoreCount += _pointsPerHit;
        ScoreChanged?.Invoke(_scoreCount);
    }

    private IEnumerator RoundTimerRoutine()
    {
        float remainingTime = _roundDuration;

        while (remainingTime > 0f)
        {
            remainingTime -= Time.deltaTime;
            float ratio = Mathf.Clamp01(remainingTime / _roundDuration);
            TimeRatioChanged?.Invoke(ratio);
            yield return null;
        }

        FinishRound();
    }

    private void FinishRound()
    {
        _isRoundActive = false;
        _timerRoutine = null;

        _shooter.DisableShooting();
        _spawnZone.StopZone();

        float accuracyPercent = _shotCount > 0 ? (_hitCount / (float)_shotCount) * 100f : 0f;
        RoundFinished?.Invoke(_scoreCount, accuracyPercent);
    }

    private void StopTimerRoutine()
    {
        if (_timerRoutine != null)
        {
            StopCoroutine(_timerRoutine);
            _timerRoutine = null;
        }
    }
}