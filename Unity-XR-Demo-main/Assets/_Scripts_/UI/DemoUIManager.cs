/*
* Copyright (c) 2026 Danilo Bulatović. All rights reserved.
*
 * Project: Unity XR Demo
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
* This file is original code written by the author as teaching
* material for the course above.
*
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
* Republishing or redistributing this code, in original or modified
* form, as standalone educational material, tutorials or teaching
* resources is not permitted without prior explicit written
* permission from the author. Presenting the original implementation
* as one's own work is not permitted.
*
 * Third-party components (e.g. OpenXR, XR Interaction Toolkit, etc.) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 *
* For permission requests or to report misuse, contact:
* danilo.bulatovic@uns.ac.rs
*/
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DemoUIManager : Singleton<DemoUIManager>
{

    [SerializeField] private TMP_Text musicVolumeText;
    [SerializeField] private Slider musicSlider;

    [SerializeField] private TMP_Text effectsVolumeText;
    [SerializeField] private Slider effectsSlider;

    [SerializeField] private TMP_Text handednessText;

    [SerializeField] private TMP_Text pauseText;

    private bool isPaused = false;

    private void Start()
    {
        float music = SettingsManager.Instance.MusicVolume;
        float effects = SettingsManager.Instance.EffectsVolume;

        musicSlider.SetValueWithoutNotify(music);
        effectsSlider.SetValueWithoutNotify(effects);

        UpdateMusicText(music);
        UpdateEffectsText(effects);
        UpdateHandednessText();
    }

    public void OnMusicSliderChange()
    {
        SettingsManager.Instance.SetMusicVolume(musicSlider.value);
        UpdateMusicText(musicSlider.value);
    }

    public void OnEffectsSliderChange()
    {
        SettingsManager.Instance.SetEffectsVolume(effectsSlider.value);
        UpdateEffectsText(effectsSlider.value);
    }

    private void UpdateMusicText(float value)
    {
        musicVolumeText.text = "Music Volume: " + ToPercent(value) + " %";
    }

    private void UpdateEffectsText(float value)
    {
        effectsVolumeText.text = "Effects Volume: " + ToPercent(value) + " %";
    }

    private void UpdatePauseText()
    {
        pauseText.text = isPaused ? "Resume" : "Pause";
    }

    private static int ToPercent(float value) => (int)(Math.Round(value, 2) * 100);
    public void OnHandednessClick()
    {
        SettingsManager.Instance.SetHandedness(!SettingsManager.Instance.IsRightHanded);
        UpdateHandednessText();
    }

    private void UpdateHandednessText()
    {
        handednessText.text = "Dominant hand: " + (SettingsManager.Instance.IsRightHanded ? "Right" : "Left");
    }

    public void OnRestartClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
    }

    public void OnPauseClick()
    {
        isPaused = !isPaused;

        if (isPaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;

        UpdatePauseText();
    }

    public void OnQuitClick()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

}
