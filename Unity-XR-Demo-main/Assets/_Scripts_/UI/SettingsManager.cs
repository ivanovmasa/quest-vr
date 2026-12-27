using System;
using UnityEngine;

public class SettingsManager: PersistentSingleton<SettingsManager>
{
    private const string MusicVolumeKey = "MusicVolume";
    private const string EffectsVolumeKey = "EffectsVolume";
    private const string IsRightHandedKey = "IsRightHanded";

    public float MusicVolume { get; private set; }
    public float EffectsVolume { get; private set; }

    public bool IsRightHanded
    {
        get => PlayerPrefs.GetInt(IsRightHandedKey, 1) == 1;
        set => PlayerPrefs.SetInt(IsRightHandedKey, value ? 1 : 0);
    }

    public event Action VolumeChanged;
    public event Action HandednessChanged;

    protected override void Awake()
    {
        base.Awake();
        if (Instance != this) return;
        Load();
    }

    public void Load()
    {
        MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
        EffectsVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsVolumeKey, 1f));
        IsRightHanded = PlayerPrefs.GetInt(IsRightHandedKey, 1) == 1;
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        VolumeChanged?.Invoke();
    }

    public void SetEffectsVolume(float volume)
    {
        EffectsVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(EffectsVolumeKey, EffectsVolume);
        VolumeChanged?.Invoke();
    }

    public void SetHandedness(bool isRightHanded)
    {
        IsRightHanded = isRightHanded;
        PlayerPrefs.SetInt(IsRightHandedKey, isRightHanded ? 1 : 0);
        HandednessChanged?.Invoke();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();  
    }
    protected override void OnApplicationQuit()
    {
        PlayerPrefs.Save();
        base.OnApplicationQuit();
    }

}
