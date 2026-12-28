using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Door : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRSimpleInteractable handle;
    [Tooltip("Empty object placed on the hinge line; the door mesh is its child.")]
    [SerializeField] private Transform hinge;

    [Header("Rotation")]
    [Tooltip("Axis the door turns around, in the hinge parent's local space (usually up).")]
    [SerializeField] private Vector3 localHingeAxis = Vector3.up;
    [Tooltip("Swap these to make the door open the other way (e.g. -90 and 0).")]
    [SerializeField] private float minAngle = 0f;
    [SerializeField] private float maxAngle = 90f;
    [Tooltip("If true, the door only moves while held with two hands.")]
    [SerializeField] private bool requireTwoHands = false;

    [Header("Haptics")]
    [SerializeField] private float hapticStrength = 0.4f;
    [Tooltip("Door speed (degrees per second) that gives full-strength vibration.")]
    [SerializeField] private float speedForFullHaptics = 90f;

    [Header("Audio")]
    [SerializeField] private AudioSource creakAudio;
    [Tooltip("One of these is picked at random each time the door starts creaking.")]
    [SerializeField] private AudioClip[] creakSounds;

    private readonly List<IXRSelectInteractor> holdingHands = new List<IXRSelectInteractor>();

    private Quaternion closedLocalRotation;
    private float currentAngle;          
    private float angleAtGrab;
    private Vector3 handDirectionAtGrab;

    [Tooltip("How long the door must stand still before the creak pauses.")]
    [SerializeField] private float pauseDelay = 0.25f;

    private float stillTime;
    private bool creakPaused;
    private bool creakStartedThisGrab;

    private void Awake()
    {
        if (minAngle > maxAngle)
            (minAngle, maxAngle) = (maxAngle, minAngle);

        closedLocalRotation = hinge.localRotation;
        localHingeAxis = localHingeAxis.normalized;
    }

    private void OnEnable()
    {
        handle.selectEntered.AddListener(OnGrabbed);
        handle.selectExited.AddListener(OnReleased);
    }

    private void OnDisable()
    {
        handle.selectEntered.RemoveListener(OnGrabbed);
        handle.selectExited.RemoveListener(OnReleased);
        holdingHands.Clear();
        if (creakAudio != null) creakAudio.Stop();
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        holdingHands.Add(args.interactorObject);
        StartNewPull();

        if (holdingHands.Count == 1)
            PrepareCreak();
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        holdingHands.Remove(args.interactorObject);
        StartNewPull();

        if (holdingHands.Count == 0)
            StopCreak();
    }

    private void PrepareCreak()
    {
        if (creakAudio == null) return;

        if (creakSounds != null && creakSounds.Length > 0)
            creakAudio.clip = creakSounds[Random.Range(0, creakSounds.Length)];

        if (SettingsManager.Instance != null)
            creakAudio.volume = SettingsManager.Instance.EffectsVolume;

        creakAudio.Stop();
        creakPaused = false;
        creakStartedThisGrab = false;
        stillTime = 0f;
    }

    private void StopCreak()
    {
        if (creakAudio != null) creakAudio.Stop();
        creakPaused = false;
    }

    private void StartNewPull()
    {
        angleAtGrab = currentAngle;
        handDirectionAtGrab = GetHandDirectionAroundHinge();
    }

    private void Update()
    {
        int requiredHands = requireTwoHands ? 2 : 1;
        if (holdingHands.Count < requiredHands)
        {
            if (holdingHands.Count < requiredHands)
                return;
            return;
        }

        Vector3 handDirection = GetHandDirectionAroundHinge();
        if (handDirection == Vector3.zero || handDirectionAtGrab == Vector3.zero) return;

        float handAngle = Vector3.SignedAngle(handDirectionAtGrab, handDirection, GetWorldHingeAxis());

        float previousAngle = currentAngle;
        currentAngle = Mathf.Clamp(angleAtGrab + handAngle, minAngle, maxAngle);
        hinge.localRotation = Quaternion.AngleAxis(currentAngle, localHingeAxis) * closedLocalRotation;

        float speed = Mathf.Abs(currentAngle - previousAngle) / Time.deltaTime;
        UpdateFeedback(speed);
    }

    private Vector3 GetHandDirectionAroundHinge()
    {
        if (holdingHands.Count == 0) return Vector3.zero;

        Vector3 sum = Vector3.zero;
        foreach (var hand in holdingHands)
            sum += hand.GetAttachTransform(handle).position;
        Vector3 averageHandPosition = sum / holdingHands.Count;

        Vector3 flatDirection = Vector3.ProjectOnPlane(averageHandPosition - hinge.position, GetWorldHingeAxis());
        return flatDirection.magnitude < 0.05f ? Vector3.zero : flatDirection;
    }

    private Vector3 GetWorldHingeAxis()
    {
        return hinge.parent != null ? hinge.parent.TransformDirection(localHingeAxis) : localHingeAxis;
    }

    private void UpdateFeedback(float speed)
    {
        bool moving = speed > 1f;

        if (moving)
        {
            float amplitude = hapticStrength * Mathf.Clamp01(speed / speedForFullHaptics);
            foreach (var hand in holdingHands)
            {
                if (hand is XRBaseControllerInteractor controllerInteractor)
                    controllerInteractor.SendHapticImpulse(amplitude, Time.deltaTime * 2f);
            }
        }

        if (creakAudio == null) return;

        if (moving)
        {
            stillTime = 0f;

            if (creakPaused)
            {
                creakAudio.UnPause();
                creakPaused = false;
            }
            else if (!creakAudio.isPlaying && (creakAudio.loop || !creakStartedThisGrab))
            {
                creakAudio.Play();
                creakStartedThisGrab = true;
            }
        }
        else
        {
            stillTime += Time.deltaTime;
            if (stillTime >= pauseDelay && creakAudio.isPlaying)
            {
                creakAudio.Pause();
                creakPaused = true;
            }
        }
    }
}
