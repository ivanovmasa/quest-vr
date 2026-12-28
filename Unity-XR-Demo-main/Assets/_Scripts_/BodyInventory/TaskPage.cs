using NavKeypad;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TaskPage : MonoBehaviour
{
    [Header("Task Texts")]
    [SerializeField] private TMP_Text batteriesText;
    [SerializeField] private TMP_Text pipesText;
    [SerializeField] private TMP_Text passwordText;
    [SerializeField] private TMP_Text launchText;

    [Header("Sources")]
    [SerializeField] private XRSocketInteractor[] cellSlots;
    [SerializeField] private string powerCellTag = "Collectable";
    [SerializeField] private PipeLock[] pipeLocks;
    [SerializeField] private Keypad keypad;
    [SerializeField] private LaunchButton launchButton;

    [Header("Colors")]
    [SerializeField] private Color todoColor = Color.white;
    [SerializeField] private Color doneColor = new Color(0.2f, 0.9f, 0.3f);

    private bool passwordEntered;
    private bool launched;

    private void OnEnable()
    {
        foreach (var slot in cellSlots)
        {
            slot.selectEntered.AddListener(OnSlotChanged);
            slot.selectExited.AddListener(OnSlotChanged);
        }
        foreach (var pipeLock in pipeLocks)
        {
            pipeLock.onLocked.AddListener(Refresh);
            pipeLock.onUnlocked.AddListener(Refresh);
        }
        keypad.OnAccessGranted.AddListener(OnPasswordEntered);
        launchButton.onLaunched.AddListener(OnLaunched);

        Refresh();
    }

    private void OnDisable()
    {
        foreach (var slot in cellSlots)
        {
            slot.selectEntered.RemoveListener(OnSlotChanged);
            slot.selectExited.RemoveListener(OnSlotChanged);
        }
        foreach (var pipeLock in pipeLocks)
        {
            pipeLock.onLocked.RemoveListener(Refresh);
            pipeLock.onUnlocked.RemoveListener(Refresh);
        }
        keypad.OnAccessGranted.RemoveListener(OnPasswordEntered);
        launchButton.onLaunched.RemoveListener(OnLaunched);
    }

    private void OnSlotChanged(BaseInteractionEventArgs args) => Refresh();
    private void OnPasswordEntered() { passwordEntered = true; Refresh(); }
    private void OnLaunched() { launched = true; Refresh(); }

    private void Refresh()
    {
        int cells = 0;
        foreach (var slot in cellSlots)
            if (slot.hasSelection && slot.firstInteractableSelected.transform.CompareTag(powerCellTag))
                cells++;

        int pipes = 0;
        foreach (var pipeLock in pipeLocks)
            if (pipeLock.IsConnected) pipes++;

        SetTask(batteriesText, $"Collect batteries {cells}/{cellSlots.Length}", cells >= cellSlots.Length);
        SetTask(pipesText, $"Connect the pipes {pipes}/{pipeLocks.Length}", pipes >= pipeLocks.Length);
        SetTask(passwordText, "Enter the password", passwordEntered);
        SetTask(launchText, "Launch the ship", launched);
    }

    private void SetTask(TMP_Text text, string label, bool done)
    {
        text.text = label;
        text.color = done ? doneColor : todoColor;
    }
}
