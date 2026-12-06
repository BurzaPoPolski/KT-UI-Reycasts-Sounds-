using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private Shooter _shooter;
    [SerializeField] private Transform _iconsContainer;
    [SerializeField] private Image _ammoIconPrefab;
    [SerializeField] private Button _reloadButton;
    [SerializeField] private TMP_Text _reloadLabel;

    private readonly List<Image> _spawnedIcons = new List<Image>();

    private void Awake()
    {
        BuildIcons(_shooter.MaxAmmoCount);
    }

    private void OnEnable()
    {
        _shooter.AmmoChanged += UpdateAmmoDisplay;
        _shooter.ReloadStateChanged += UpdateReloadDisplay;

        if (_reloadButton != null)
            _reloadButton.onClick.AddListener(_shooter.StartReload);
    }

    private void OnDisable()
    {
        _shooter.AmmoChanged -= UpdateAmmoDisplay;
        _shooter.ReloadStateChanged -= UpdateReloadDisplay;

        if (_reloadButton != null)
            _reloadButton.onClick.RemoveListener(_shooter.StartReload);
    }

    private void BuildIcons(int maxCount)
    {
        for (int i = 0; i < maxCount; i++)
        {
            Image icon = Instantiate(_ammoIconPrefab, _iconsContainer);
            _spawnedIcons.Add(icon);
        }
    }

    private void UpdateAmmoDisplay(int currentCount, int maxCount)
    {
        if (_spawnedIcons.Count != maxCount)
        {
            ClearIcons();
            BuildIcons(maxCount);
        }

        for (int i = 0; i < _spawnedIcons.Count; i++)
        {
            _spawnedIcons[i].gameObject.SetActive(i < currentCount);
        }
    }

    private void UpdateReloadDisplay(bool isReloading)
    {
        if (_reloadLabel != null)
            _reloadLabel.gameObject.SetActive(isReloading);
    }

    private void ClearIcons()
    {
        foreach (Image icon in _spawnedIcons)
        {
            if (icon != null)
                Destroy(icon.gameObject);
        }

        _spawnedIcons.Clear();
    }
}