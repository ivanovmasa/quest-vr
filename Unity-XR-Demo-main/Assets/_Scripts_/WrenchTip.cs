using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class WrenchTip : MonoBehaviour
{
    [SerializeField] private XRGrabInteractable wrench;
    [Tooltip("How long the tip must touch the pipe to lock/unlock it.")]
    [SerializeField] private float holdTime = 0.6f;

    [Header("Haptics")]
    [SerializeField] private float tickStrength = 0.2f;
    [SerializeField] private float doneStrength = 0.7f;

    private readonly HashSet<PipeLock> touchedLocks = new HashSet<PipeLock>();
    private PipeLock target;
    private float timer;
    private bool toggledThisTouch;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        var pipeLock = PipeLock.FindLockFor(other.GetComponentInParent<XRGrabInteractable>());
        if (pipeLock != null) touchedLocks.Add(pipeLock);
    }

    private void OnTriggerExit(Collider other)
    {
        var pipeLock = PipeLock.FindLockFor(other.GetComponentInParent<XRGrabInteractable>());
        if (pipeLock != null) touchedLocks.Remove(pipeLock);
    }

    private void Update()
    {
        PipeLock current = GetTouchedLock();

        if (current == null || !IsHeldByPlayer())
        {
            ResetHold();
            return;
        }

        if (current != target)
        {
            target = current;
            timer = 0f;
            toggledThisTouch = false;
        }

        if (toggledThisTouch) return;

        float previousTime = timer;
        timer += Time.deltaTime;

        // Small "ratchet" ticks while turning the wrench.
        if (Mathf.FloorToInt(timer / 0.15f) > Mathf.FloorToInt(previousTime / 0.15f))
            SendHaptic(tickStrength, 0.03f);

        if (timer >= holdTime)
        {
            current.Toggle();
            toggledThisTouch = true;
            SendHaptic(doneStrength, 0.12f);
        }
    }

    private PipeLock GetTouchedLock()
    {
        foreach (var pipeLock in touchedLocks)
        {
            if (pipeLock != null && pipeLock.HasPipe) return pipeLock;
        }
        return null;
    }

    private bool IsHeldByPlayer()
    {
        foreach (var interactor in wrench.interactorsSelecting)
        {
            if (!(interactor is XRSocketInteractor)) return true;
        }
        return false;
    }

    private void ResetHold()
    {
        target = null;
        timer = 0f;
        toggledThisTouch = false;
    }

    private void SendHaptic(float strength, float duration)
    {
        foreach (var interactor in wrench.interactorsSelecting)
        {
            if (interactor is XRBaseControllerInteractor controller)
                controller.SendHapticImpulse(strength, duration);
        }
    }
}
