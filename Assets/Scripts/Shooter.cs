using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    public event Action<int, int> AmmoChanged;
    public event Action<bool> ReloadStateChanged;
    public event Action ShotFired;

    [Header("Стрельба")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _targetLayer;
    [SerializeField] private float _maxShotDistance = 100f;

    [Header("Боезапас и перезарядка")]
    [SerializeField] private int _maxAmmoCount = 6;
    [SerializeField] private float _reloadDuration = 1f;

    [Header("Звуки")]
    [SerializeField] private AudioSource _effectsSource;
    [SerializeField] private AudioClip _missClip;
    [SerializeField] private AudioClip _reloadClip;

    private int _ammoCount;
    private bool _isReloading;
    private bool _isShootingAllowed;
    private Coroutine _reloadRoutine;
    private WaitForSeconds _reloadWait;

    public int MaxAmmoCount => _maxAmmoCount;

    private void Awake()
    {
        _reloadWait = new WaitForSeconds(_reloadDuration);
    }

    private void OnDisable()
    {
        StopReloadRoutine();
    }

    private void Update()
    {
        if (_isShootingAllowed == false || Time.timeScale == 0f)
            return;

        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            StartReload();

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            TryShoot();
    }

    public void EnableShooting()
    {
        StopReloadRoutine();
        _isReloading = false;
        _isShootingAllowed = true;
        _ammoCount = _maxAmmoCount;

        ReloadStateChanged?.Invoke(false);
        AmmoChanged?.Invoke(_ammoCount, _maxAmmoCount);
    }

    public void DisableShooting()
    {
        _isShootingAllowed = false;
        StopReloadRoutine();
        _isReloading = false;
        ReloadStateChanged?.Invoke(false);
    }

    public void StartReload()
    {
        if (_isShootingAllowed == false || _isReloading || _ammoCount >= _maxAmmoCount)
            return;

        _reloadRoutine = StartCoroutine(ReloadRoutine());
    }

    private void TryShoot()
    {
        if (_isReloading || _ammoCount <= 0)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        _ammoCount--;
        AmmoChanged?.Invoke(_ammoCount, _maxAmmoCount);
        ShotFired?.Invoke();

        PerformRaycast();
    }

    private void PerformRaycast()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hitInfo, _maxShotDistance, _targetLayer))
        {
            if (hitInfo.collider.TryGetComponent(out Target target))
            {
                target.TakeHit();
                return;
            }
        }

        PlayClip(_missClip);
    }

    private IEnumerator ReloadRoutine()
    {
        _isReloading = true;
        ReloadStateChanged?.Invoke(true);
        PlayClip(_reloadClip);

        yield return _reloadWait;

        _ammoCount = _maxAmmoCount;
        _isReloading = false;
        _reloadRoutine = null;

        AmmoChanged?.Invoke(_ammoCount, _maxAmmoCount);
        ReloadStateChanged?.Invoke(false);
    }

    private void StopReloadRoutine()
    {
        if (_reloadRoutine != null)
        {
            StopCoroutine(_reloadRoutine);
            _reloadRoutine = null;
        }
    }

    private void PlayClip(AudioClip clip)
    {
        if (_effectsSource != null && clip != null)
            _effectsSource.PlayOneShot(clip);
    }
}