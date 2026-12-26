using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class PokeButton : MonoBehaviour
{
    public UnityEvent onPressed;
    [SerializeField] private float cooldown = 0.3f;
    [SerializeField] private float hapticStrength = 0.3f;

    private XRSimpleInteractable interactable;
    private float lastPressTime = -1f;

    private void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        restPosition = transform.localPosition;
    }

    private void OnEnable() => interactable.selectEntered.AddListener(OnSelected);
    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnSelected);
        StopAllCoroutines();
        transform.localPosition = restPosition;
        moving = false;
    }

    private bool moving;
    private Vector3 restPosition;

    [Header("Button Animation Settings")]
    [SerializeField] private float buttonSpeed = 0.1f;
    [SerializeField] private float moveDistance = 0.0025f;
    [SerializeField] private float buttonPressedTime = 0.1f;

    [Tooltip("Direction the button moves when pressed, in the button's own space (e.g. -Y for a button facing up).")]
    [SerializeField] private Vector3 pressDirection = Vector3.down;


    private void OnSelected(SelectEnterEventArgs args)
    {
        if (Time.time - lastPressTime < cooldown || moving) return;
        lastPressTime = Time.time;

        onPressed.Invoke();
        StartCoroutine(MoveSmooth());

        if (args.interactorObject is XRBaseControllerInteractor controller)
            controller.SendHapticImpulse(hapticStrength, 0.05f);
    }

    private IEnumerator MoveSmooth()
    {
        moving = true;

        Vector3 offset = transform.localRotation * pressDirection.normalized * moveDistance;
        Vector3 releasedPosition = restPosition;
        Vector3 pressedPosition = releasedPosition + offset;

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
}
