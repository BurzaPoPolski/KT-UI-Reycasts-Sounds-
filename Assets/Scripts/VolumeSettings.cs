using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    private const string MusicVolumeParameter = "MusicVolume";
    private const string EffectsVolumeParameter = "EffectsVolume";
    private const float MutedDecibels = -80f;
    private const float DecibelMultiplier = 20f;

    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _effectsSlider;
    [SerializeField] private Toggle _muteToggle;

    private bool _isMuted;

    private void OnEnable()
    {
        _musicSlider.onValueChanged.AddListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.AddListener(ApplyEffectsVolume);
        _muteToggle.onValueChanged.AddListener(ToggleMute);
    }

    private void OnDisable()
    {
        _musicSlider.onValueChanged.RemoveListener(ApplyMusicVolume);
        _effectsSlider.onValueChanged.RemoveListener(ApplyEffectsVolume);
        _muteToggle.onValueChanged.RemoveListener(ToggleMute);
    }

    private void Start()
    {
        _isMuted = _muteToggle.isOn;
        ApplyAllVolumes();
    }

    private void ApplyMusicVolume(float value)
    {
        float decibels = _isMuted ? MutedDecibels : ConvertToDecibels(value);
        _audioMixer.SetFloat(MusicVolumeParameter, decibels);
    }

    private void ApplyEffectsVolume(float value)
    {
        float decibels = _isMuted ? MutedDecibels : ConvertToDecibels(value);
        _audioMixer.SetFloat(EffectsVolumeParameter, decibels);
    }

    private void ToggleMute(bool isMuted)
    {
        _isMuted = isMuted;
        ApplyAllVolumes();
    }

    private void ApplyAllVolumes()
    {
        ApplyMusicVolume(_musicSlider.value);
        ApplyEffectsVolume(_effectsSlider.value);
    }

    private float ConvertToDecibels(float linearValue)
    {
        return Mathf.Log10(linearValue) * DecibelMultiplier;
    }
}