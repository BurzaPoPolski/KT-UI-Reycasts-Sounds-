using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(AudioSource))]
public class Target : MonoBehaviour
{
    public event Action<Target> Hit;

    [Header("Звуки попадания")]
    [SerializeField] private AudioClip[] _hitClips;
    [SerializeField] private float _minPitch = 0.9f;
    [SerializeField] private float _maxPitch = 1.1f;

    private Collider _collider;
    private Renderer[] _renderers;
    private AudioSource _audioSource;
    private bool _isHit;

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        _renderers = GetComponentsInChildren<Renderer>();
        _audioSource = GetComponent<AudioSource>();
    }

    public void TakeHit()
    {
        if (_isHit)
            return;

        _isHit = true;
        _collider.enabled = false;
        HideVisuals();

        float destroyDelay = PlayRandomHitSound();
        Hit?.Invoke(this);

        Destroy(gameObject, destroyDelay);
    }

    private void HideVisuals()
    {
        foreach (Renderer targetRenderer in _renderers)
        {
            targetRenderer.enabled = false;
        }
    }

    private float PlayRandomHitSound()
    {
        if (_hitClips == null || _hitClips.Length == 0)
            return 0f;

        int randomIndex = UnityEngine.Random.Range(0, _hitClips.Length);
        AudioClip selectedClip = _hitClips[randomIndex];

        _audioSource.pitch = UnityEngine.Random.Range(_minPitch, _maxPitch);
        _audioSource.PlayOneShot(selectedClip);

        return selectedClip.length;
    }
}