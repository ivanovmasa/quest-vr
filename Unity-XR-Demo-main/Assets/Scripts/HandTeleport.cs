using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Hands;
using UnityEngine.XR.Interaction.Toolkit;

public class HandTeleport : MonoBehaviour
{
    [SerializeField] private Handedness handedness = Handedness.Left;

    [Header("Interactors")]
    [SerializeField] private XRRayInteractor normalRay;
    [SerializeField] private XRRayInteractor teleportRay;

    [Header("Palm Gesture")]
    [Tooltip("The XR Origin (XR Rig). Hand poses are relative to it.")]
    [SerializeField] private Transform xrOrigin;
    [Tooltip("How much the palm must face up to count as the gesture (1 = straight up).")]
    [SerializeField, Range(0f, 1f)] private float enterThreshold = 0.7f;
    [Tooltip("The palm must drop below this before the gesture can be used again.")]
    [SerializeField, Range(0f, 1f)] private float exitThreshold = 0.4f;
    [Tooltip("Tick if the gesture reacts to the palm facing DOWN instead of up.")]
    [SerializeField] private bool invertPalmDirection = false;

    [Header("Teleport Mode")]
    [Tooltip("Teleport mode turns off after this many seconds without teleporting.")]
    [SerializeField] private float teleportModeTimeout = 6f;

    private static readonly List<XRHandSubsystem> subsystems = new List<XRHandSubsystem>();
    private XRHandSubsystem handSubsystem;

    private bool teleportMode;
    private bool palmWasUp;
    private float teleportModeTimer;
    private bool exitNextFrame;

    private void OnEnable()
    {
        teleportRay.selectExited.AddListener(OnTeleportReleased);
        SetTeleportMode(false);
    }

    private void OnDisable()
    {
        teleportRay.selectExited.RemoveListener(OnTeleportReleased);
    }

    private void Update()
    {
        if (exitNextFrame)
        {
            exitNextFrame = false;
            SetTeleportMode(false);
        }

        if (!TryGetHandSubsystem()) return;

        XRHand hand = handedness == Handedness.Left ? handSubsystem.leftHand : handSubsystem.rightHand;
        if (!hand.isTracked)
        {
            SetTeleportMode(false);
            palmWasUp = false;
            return;
        }

        if (normalRay.isSelectActive || teleportRay.isSelectActive) return;

        UpdatePalmGesture(hand);
        UpdateTimeout();
    }

    private void UpdatePalmGesture(XRHand hand)
    {
        if (!hand.GetJoint(XRHandJointID.Palm).TryGetPose(out Pose palmPose)) return;

        float palmUp = GetPalmUpAmount(palmPose);
        bool palmIsUp = palmWasUp ? palmUp > exitThreshold : palmUp > enterThreshold;
        if (palmIsUp && !palmWasUp)
            SetTeleportMode(!teleportMode);

        palmWasUp = palmIsUp;
    }

    private void UpdateTimeout()
    {
        if (!teleportMode) return;

        teleportModeTimer += Time.deltaTime;
        if (teleportModeTimer >= teleportModeTimeout)
            SetTeleportMode(false);
    }

    private void OnTeleportReleased(SelectExitEventArgs args)
    {
        exitNextFrame = true;
    }

    private float GetPalmUpAmount(Pose palmPose)
    {
        Vector3 palmNormal = palmPose.rotation * Vector3.down;
        if (invertPalmDirection) palmNormal = -palmNormal;

        Vector3 worldPalmNormal = xrOrigin.rotation * palmNormal;
        return Vector3.Dot(worldPalmNormal, Vector3.up);
    }

    private bool TryGetHandSubsystem()
    {
        if (handSubsystem != null && handSubsystem.running) return true;

        SubsystemManager.GetSubsystems(subsystems);
        handSubsystem = null;
        foreach (var subsystem in subsystems)
        {
            if (subsystem.running)
            {
                handSubsystem = subsystem;
                break;
            }
        }
        return handSubsystem != null;
    }

    private void SetTeleportMode(bool enabled)
    {
        teleportMode = enabled;
        teleportModeTimer = 0f;
        normalRay.gameObject.SetActive(!enabled);
        teleportRay.gameObject.SetActive(enabled);
    }
}
