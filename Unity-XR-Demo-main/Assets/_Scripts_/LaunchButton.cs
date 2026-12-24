using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LaunchButton : MonoBehaviour
{
    [Header("Button Animation Settings")]
    [SerializeField] private float buttonSpeed = 0.1f;
    [SerializeField] private float moveDistance = 0.0025f;
    [SerializeField] private float buttonPressedTime = 0.1f;

    [Header("Unlocking")]
    [Tooltip("If true, the button does nothing until Unlock() is called (e.g. by the keypad).")]
    [SerializeField] private bool requireUnlock = true;

    [Header("Haptics")]
    [SerializeField] private float hapticStrength = 0.5f;
    [SerializeField] private float hapticDuration = 0.1f;

    [Header("Outside")]
    [SerializeField] private Transform outside;
    [SerializeField] private float dropDistance = 600f;
    [SerializeField] private float launchDuration = 8f;

    [Header("Effects")]
    [SerializeField] private AudioClip launchAudio;
    [SerializeField] private float delayBeforeLiftoff = 2f;

    [Header("Skybox")]
    [SerializeField] private float skyboxPitch = 30f;

    private XRSimpleInteractable interactable;
    private Material skyMat;
    private bool unlocked;
    private bool launched;
    private bool moving;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        unlocked = !requireUnlock;

        skyMat = new Material(RenderSettings.skybox);
        RenderSettings.skybox = skyMat;
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnPressed);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnPressed);
    }

    public void Unlock()
    {
        unlocked = true;
    }

    private void OnPressed(SelectEnterEventArgs args)
    {
        if (moving) return;

        StartCoroutine(MoveSmooth());

        if (args.interactorObject is XRBaseControllerInteractor controller)
            controller.SendHapticImpulse(hapticStrength, hapticDuration);

        if (unlocked) StartLaunch();
    }

    public void StartLaunch()
    {
        if (launched) return;
        launched = true;
        StartCoroutine(LaunchRoutine());
    }


    private IEnumerator MoveSmooth()
    {
        moving = true;

        Vector3 releasedPosition = transform.localPosition;
        Vector3 pressedPosition = releasedPosition + new Vector3(0, -moveDistance, 0);

        yield return MoveBetween(releasedPosition, pressedPosition);
        yield return new WaitForSeconds(buttonPressedTime);
        yield return MoveBetween(pressedPosition, releasedPosition);

        moving = false;
    }

    private IEnumerator MoveBetween(Vector3 from, Vector3 to)
    {
        float elapsedTime = 0f;
        while (elapsedTime < buttonSpeed)
        {
            elapsedTime += Time.deltaTime;
            transform.localPosition = Vector3.Lerp(from, to, Mathf.Clamp01(elapsedTime / buttonSpeed));
            yield return null;
        }
        transform.localPosition = to;
    }


    private IEnumerator LaunchRoutine()
    {
        if (launchAudio != null) AudioManager.Instance.PlaySound(launchAudio);

        yield return new WaitForSeconds(delayBeforeLiftoff);

        Vector3 start = outside.position;
        Vector3 end = start + Vector3.down * dropDistance;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / launchDuration;
            float eased = t * t; 
            outside.position = Vector3.Lerp(start, end, eased);
            skyMat.SetFloat("_Pitch", Mathf.Lerp(0f, skyboxPitch, eased));
            yield return null;
        }
    }
}
