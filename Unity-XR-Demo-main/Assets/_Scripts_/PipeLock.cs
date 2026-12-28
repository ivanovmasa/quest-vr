using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class PipeLock : MonoBehaviour
{
    [Tooltip("The interaction layers hands and controllers use for grabbing (usually Default).")]
    [SerializeField] private InteractionLayerMask handLayers;

    [Header("Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lockSound;
    [SerializeField] private AudioClip unlockSound;
    public UnityEvent onLocked;
    public UnityEvent onUnlocked;

    private static readonly Dictionary<XRGrabInteractable, PipeLock> locksByPipe =
        new Dictionary<XRGrabInteractable, PipeLock>();

    private XRSocketInteractor socket;
    private XRGrabInteractable currentPipe;
    private InteractionLayerMask originalPipeLayers;

    [Header("Correct Pipe")]
    [Tooltip("The one pipe that belongs in this slot.")]
    [SerializeField] private XRGrabInteractable correctPipe;
    [Tooltip("Played on top of the lock sound when the correct pipe is locked here.")]
    [SerializeField] private AudioClip correctPipeSound;
    [Tooltip("Played instead of the lock sound when a wrong pipe is locked here.")]
    [SerializeField] private AudioClip wrongPipeSound;

    public bool HasCorrectPipe => currentPipe != null && currentPipe == correctPipe;

    // Locked AND the right pipe: this is what counts as "connected".
    public bool IsConnected => IsLocked && HasCorrectPipe;


    public bool IsLocked { get; private set; }
    public bool HasPipe => currentPipe != null;

    public static PipeLock FindLockFor(XRGrabInteractable pipe)
    {
        return pipe != null && locksByPipe.TryGetValue(pipe, out var pipeLock) ? pipeLock : null;
    }

    private void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    private void OnEnable()
    {
        socket.selectEntered.AddListener(OnPipePlaced);
        socket.selectExited.AddListener(OnPipeRemoved);
    }

    private void OnDisable()
    {
        socket.selectEntered.RemoveListener(OnPipePlaced);
        socket.selectExited.RemoveListener(OnPipeRemoved);
        if (currentPipe != null) locksByPipe.Remove(currentPipe);
    }

    private void OnPipePlaced(SelectEnterEventArgs args)
    {
        currentPipe = args.interactableObject as XRGrabInteractable;
        if (currentPipe != null) locksByPipe[currentPipe] = this;
    }

    private void OnPipeRemoved(SelectExitEventArgs args)
    {
        if (currentPipe != null) locksByPipe.Remove(currentPipe);
        currentPipe = null;
        IsLocked = false;
    }

    public void Toggle()
    {
        if (currentPipe == null) return;
        if (IsLocked) Unlock();
        else Lock();
    }

    private void Lock()
    {
        originalPipeLayers = currentPipe.interactionLayers;
        currentPipe.interactionLayers = originalPipeLayers.value & ~handLayers.value;
        IsLocked = true;

        if (HasCorrectPipe)
        {
            PlaySound(lockSound);
            PlaySound(correctPipeSound);
        }
        else
        {
            PlaySound(wrongPipeSound);
        }
    }

    private void Unlock()
    {
        currentPipe.interactionLayers = originalPipeLayers;
        IsLocked = false;

        PlaySound(unlockSound);
        onUnlocked?.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
