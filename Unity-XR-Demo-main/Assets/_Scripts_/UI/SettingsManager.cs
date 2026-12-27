using System;
using UnityEngine;

public class SettingsManager: PersistentSingleton<SettingsManager>
{
    private const string MusicVolumeKey = "MusicVolume";
    private const string EffectsVolumeKey = "EffectsVolume";

    public float MusicVolume { get; private set; }
    public float EffectsVolume { get; private set; }

    public event Action VolumeChanged;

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
