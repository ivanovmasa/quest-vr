using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StartMenuFlow : MonoBehaviour
{
    private const string TutorialSeenKey = "TutorialSeen";

    [Header("Panels (in order)")]
    [SerializeField] private GameObject safetyPanel;
    [SerializeField] private GameObject setupPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject tutorialPanel;

    [Header("Player")]
    [Tooltip("XR Origin > Locomotion System: disabled while the menu is open.")]
    [SerializeField] private GameObject locomotionSystem;
    [SerializeField] private BodyAnchor body;
    [Tooltip("The menu root, hidden when the game starts.")]
    [SerializeField] private GameObject menuRoot;

    [Header("Setup")]
    [SerializeField] private TMP_Text handednessText;

    private void Start()
    {
        locomotionSystem.SetActive(false);
        ShowOnly(safetyPanel);
    }

    public void OnSafetyAccepted() => ShowOnly(setupPanel);

    public void OnCalibrate()
    {
        body.Calibrate();
        ShowOnly(mainMenuPanel);
    }

    public void OnPlay()
    {
        if (PlayerPrefs.GetInt(TutorialSeenKey, 0) == 0)
        {
            ShowOnly(tutorialPanel);
            return;
        }
        StartGame();
    }

    public void OnOpenTutorial() => ShowOnly(tutorialPanel);

    public void OnTutorialFinished()
    {
        PlayerPrefs.SetInt(TutorialSeenKey, 1);
        PlayerPrefs.Save();
        StartGame();
    }

    public void OnQuit()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    private void StartGame()
    {
        menuRoot.SetActive(false);
        locomotionSystem.SetActive(true);
    }

    private void ShowOnly(GameObject panel)
    {
        safetyPanel.SetActive(panel == safetyPanel);
        setupPanel.SetActive(panel == setupPanel);
        mainMenuPanel.SetActive(panel == mainMenuPanel);
        tutorialPanel.SetActive(panel == tutorialPanel);
    }
    public void OnHandednessClick()
    {
        SettingsManager.Instance.SetHandedness(!SettingsManager.Instance.IsRightHanded);
        UpdateHandednessText();
    }

    private void UpdateHandednessText()
    {
        handednessText.text = SettingsManager.Instance.IsRightHanded ? "Right handed" : "Left handed";
    }
}
