using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class BackpackZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRInteractionManager interactionManager;
    [Tooltip("Direct AND Ray Interactors of both hands and both controllers.")]
    [SerializeField] private XRBaseControllerInteractor[] interactors;

    [Header("Backpack")]
    [SerializeField] private int capacity = 3;
    [Tooltip("How long grip must be held inside the backpack to take an item out.")]
    [SerializeField] private float retrieveTime = 0.7f;
    [Tooltip("Only items with this tag can be stored. Leave empty to allow anything.")]
    [SerializeField] private string allowedTag = "";

    [Header("Haptics")]
    [Tooltip("Empty hand enters the backpack.")]
    [SerializeField] private float enterHapticStrength = 0.3f;
    [Tooltip("Hand holding a storable item enters: let go now to store it.")]
    [SerializeField] private float readyHapticStrength = 0.7f;
    [SerializeField] private float tickHapticStrength = 0.15f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip storeSound;
    [SerializeField] private AudioClip retrieveSound;
    [SerializeField] private AudioClip fullSound;

    private readonly List<XRGrabInteractable> storedItems = new List<XRGrabInteractable>();
    private readonly Dictionary<XRBaseControllerInteractor, bool> wasInside = new Dictionary<XRBaseControllerInteractor, bool>();
    private readonly Dictionary<XRBaseControllerInteractor, float> retrieveTimers = new Dictionary<XRBaseControllerInteractor, float>();

    private BoxCollider zone;
    public event Action ContentsChanged;
    public IReadOnlyList<XRGrabInteractable> StoredItems => storedItems;

    public int StoredCount => storedItems.Count;
    private bool IsFull => storedItems.Count >= capacity;

    private void Awake()
    {
        zone = GetComponent<BoxCollider>();
        zone.isTrigger = true;

        foreach (var interactor in interactors)
        {
            wasInside[interactor] = false;
            retrieveTimers[interactor] = 0f;
        }
    }

    private void OnEnable()
    {
        foreach (var interactor in interactors)
            interactor.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        foreach (var interactor in interactors)
            interactor.selectExited.RemoveListener(OnReleased);
    }

    private void Update()
    {
        foreach (var interactor in interactors)
        {
            if (!interactor.isActiveAndEnabled) continue;

            bool inside = IsHandInside(interactor);
            if (inside && !wasInside[interactor])
                OnHandEntered(interactor);
            wasInside[interactor] = inside;

            if (interactor is XRDirectInteractor)
                UpdateRetrieve(interactor, inside);
        }
    }

    private bool IsHandInside(XRBaseControllerInteractor interactor)
    {
        Vector3 handPosition = interactor.transform.position;
        return zone.ClosestPoint(handPosition) == handPosition;
    }

    private void OnHandEntered(XRBaseControllerInteractor interactor)
    {
        if (interactor.hasSelection)
        {
            var held = interactor.firstInteractableSelected as XRGrabInteractable;
            if (!CanBeStored(held)) return;

            if (IsFull)
            {
                SendHaptic(interactor, 0.2f, 0.05f);
                PlaySound(fullSound);
            }
            else
            {
                SendHaptic(interactor, readyHapticStrength, 0.12f);
            }
        }
        else if (interactor is XRDirectInteractor)
        {
            SendHaptic(interactor, enterHapticStrength, 0.08f);
        }
    }

    private bool CanBeStored(XRGrabInteractable item)
    {
        if (item == null) return false;
        return string.IsNullOrEmpty(allowedTag) || item.CompareTag(allowedTag);
    }


    private void OnReleased(SelectExitEventArgs args)
    {
        if (args.isCanceled) return;

        var interactor = args.interactorObject as XRBaseControllerInteractor;
        if (interactor == null || !IsHandInside(interactor)) return;

        var item = args.interactableObject as XRGrabInteractable;
        if (!CanBeStored(item)) return;

        if (IsFull)
        {
            PlaySound(fullSound);
            return; 
        }

        storedItems.Add(item);
        ContentsChanged?.Invoke();
        item.gameObject.SetActive(false);
        PlaySound(storeSound);
        SendHaptic(interactor, 0.4f, 0.1f);
    }

    private void UpdateRetrieve(XRBaseControllerInteractor hand, bool inside)
    {
        bool gripHeld = hand.xrController != null
            ? hand.xrController.selectInteractionState.active
            : hand.isSelectActive;

        bool reaching = inside && gripHeld && !hand.hasSelection && storedItems.Count > 0;
        if (!reaching)
        {
            retrieveTimers[hand] = 0f;
            return;
        }

        float previousTime = retrieveTimers[hand];
        retrieveTimers[hand] += Time.deltaTime;

        // Small ticks every 0.2 s while "searching" in the backpack.
        if (Mathf.FloorToInt(retrieveTimers[hand] / 0.2f) > Mathf.FloorToInt(previousTime / 0.2f))
            SendHaptic(hand, tickHapticStrength, 0.03f);

        if (retrieveTimers[hand] >= retrieveTime)
        {
            retrieveTimers[hand] = 0f;
            TakeOutLastItem(hand);
        }
    }

    private void TakeOutLastItem(XRBaseControllerInteractor hand)
    {
        var item = storedItems[storedItems.Count - 1];
        storedItems.RemoveAt(storedItems.Count - 1);
        ContentsChanged?.Invoke();

        Transform handAttach = hand.attachTransform != null ? hand.attachTransform : hand.transform;
        item.transform.SetPositionAndRotation(handAttach.position, handAttach.rotation);
        item.gameObject.SetActive(true);

        interactionManager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)item);

        PlaySound(retrieveSound);
        SendHaptic(hand, 0.5f, 0.1f);
    }


    private void SendHaptic(XRBaseControllerInteractor interactor, float strength, float duration)
    {
        interactor.SendHapticImpulse(strength, duration);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
