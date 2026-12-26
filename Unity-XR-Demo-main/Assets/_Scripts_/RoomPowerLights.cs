using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RoomPowerLights : MonoBehaviour
{
    [System.Serializable]
    private class LightGroup
    {
        [Tooltip("Objects switched on together: lights, glowing panels, light strips...")]
        public GameObject[] objects;
    }

    [Header("Power Cells")]
    [SerializeField] private XRSocketInteractor[] cellSlots;
    [SerializeField] private string powerCellTag = "Collectable";

    [Header("Light Groups")]
    [Tooltip("Group 1 turns on with the first cell, group 2 with the second, and so on.")]
    [SerializeField] private LightGroup[] groups;

    [Header("Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip powerOnSound;
    [SerializeField] private AudioClip powerOffSound;

    private int activeGroups = -1;

    private void OnEnable()
    {
        foreach (var slot in cellSlots)
        {
            slot.selectEntered.AddListener(OnSlotChanged);
            slot.selectExited.AddListener(OnSlotChanged);
        }
        SetActiveGroups(CountCellsInSlots(), playSound: false);
    }

    private void OnDisable()
    {
        foreach (var slot in cellSlots)
        {
            slot.selectEntered.RemoveListener(OnSlotChanged);
            slot.selectExited.RemoveListener(OnSlotChanged);
        }
    }

    private void OnSlotChanged(BaseInteractionEventArgs args)
    {
        SetActiveGroups(CountCellsInSlots(), playSound: true);
    }

    private int CountCellsInSlots()
    {
        int count = 0;
        foreach (var slot in cellSlots)
        {
            if (slot.hasSelection && slot.firstInteractableSelected.transform.CompareTag(powerCellTag))
                count++;
        }
        return count;
    }

    private void SetActiveGroups(int count, bool playSound)
    {
        count = Mathf.Clamp(count, 0, groups.Length);
        if (count == activeGroups) return;

        bool poweringUp = count > activeGroups;
        activeGroups = count;

        for (int i = 0; i < groups.Length; i++)
        {
            foreach (var obj in groups[i].objects)
            {
                if (obj != null) obj.SetActive(i < count);
            }
        }

        if (playSound && audioSource != null)
        {
            AudioClip clip = poweringUp ? powerOnSound : powerOffSound;
            if (clip != null) audioSource.PlayOneShot(clip);
        }
    }
}
