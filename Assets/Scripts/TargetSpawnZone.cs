using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetSpawnZone : MonoBehaviour
{
    public event Action TargetHit;

    [Header("Настройки мишеней")]
    [SerializeField] private Target _targetPrefab;
    [SerializeField] private int _initialTargetCount = 3;
    [SerializeField] private float _respawnDelay = 1f;

    [Header("Размеры зоны появления")]
    [SerializeField] private Vector3 _zoneSize = new Vector3(10f, 4f, 2f);

    private readonly List<Target> _activeTargets = new List<Target>();
    private readonly List<Coroutine> _respawnRoutines = new List<Coroutine>();
    private WaitForSeconds _respawnWait;
    private bool _isSpawningAllowed;

    private void Awake()
    {
        _respawnWait = new WaitForSeconds(_respawnDelay);
    }

    private void OnDisable()
    {
        ClearZone();
    }

    public void StartZone()
    {
        ClearZone();
        _isSpawningAllowed = true;

        for (int i = 0; i < _initialTargetCount; i++)
        {
            SpawnTarget();
        }
    }

    public void StopZone()
    {
        _isSpawningAllowed = false;
        StopAllRespawnRoutines();
    }

    public void ClearZone()
    {
        StopZone();

        for (int i = _activeTargets.Count - 1; i >= 0; i--)
        {
            if (_activeTargets[i] != null)
            {
                _activeTargets[i].Hit -= OnTargetHit;
                Destroy(_activeTargets[i].gameObject);
            }
        }

        _activeTargets.Clear();
    }

    private void SpawnTarget()
    {
        if (_isSpawningAllowed == false)
            return;

        Vector3 spawnPosition = GetRandomPointInZone();
        Target target = Instantiate(_targetPrefab, spawnPosition, _targetPrefab.transform.rotation, transform);

        target.Hit += OnTargetHit;
        _activeTargets.Add(target);
    }

    private void OnTargetHit(Target hitTarget)
    {
        hitTarget.Hit -= OnTargetHit;
        _activeTargets.Remove(hitTarget);
        TargetHit?.Invoke();

        if (_isSpawningAllowed)
        {
            Coroutine routine = StartCoroutine(RespawnAfterDelay());
            _respawnRoutines.Add(routine);
        }
    }

    private IEnumerator RespawnAfterDelay()
    {
        yield return _respawnWait;
        SpawnTarget();
    }

    private void StopAllRespawnRoutines()
    {
        foreach (Coroutine routine in _respawnRoutines)
        {
            if (routine != null)
                StopCoroutine(routine);
        }

        _respawnRoutines.Clear();
    }

    private Vector3 GetRandomPointInZone()
    {
        Vector3 halfSize = _zoneSize * 0.5f;
        Vector3 localPoint = new Vector3(
            UnityEngine.Random.Range(-halfSize.x, halfSize.x),
            UnityEngine.Random.Range(-halfSize.y, halfSize.y),
            UnityEngine.Random.Range(-halfSize.z, halfSize.z));

        return transform.TransformPoint(localPoint);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, _zoneSize);
    }
}