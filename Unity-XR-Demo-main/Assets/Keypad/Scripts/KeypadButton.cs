using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace NavKeypad
{
    [RequireComponent(typeof(XRSimpleInteractable))]
    public class KeypadButton : MonoBehaviour
    {
        [Header("Value")]
        [SerializeField] private string value;
        [Header("Button Animation Settings")]
        [SerializeField] private float buttonSpeed = 0.1f;
        [SerializeField] private float moveDistance = 0.0025f;
        [SerializeField] private float buttonPressedTime = 0.1f;
        [Header("Haptics")]
        [SerializeField] private float hapticStrength = 0.3f;
        [SerializeField] private float hapticDuration = 0.05f;
        [Header("Component References")]
        [SerializeField] private Keypad keypad;

        private XRSimpleInteractable interactable;
        private bool moving;

        private void Awake()
        {
            interactable = GetComponent<XRSimpleInteractable>();
        }

        private void OnEnable()
        {
            interactable.selectEntered.AddListener(OnSelected);
        }

        private void OnDisable()
        {
            interactable.selectEntered.RemoveListener(OnSelected);
        }

        private void OnSelected(SelectEnterEventArgs args)
        {
            if (moving) return;

            PressButton();

            if (args.interactorObject is XRBaseControllerInteractor controllerInteractor)
                controllerInteractor.SendHapticImpulse(hapticStrength, hapticDuration);
        }

        public void PressButton()
        {
            if (moving) return;

            keypad.AddInput(value);
            StartCoroutine(MoveSmooth());
        }

        private IEnumerator MoveSmooth()
        {
            moving = true;

            Vector3 releasedPosition = transform.localPosition;
            Vector3 pressedPosition = releasedPosition + new Vector3(0, 0, moveDistance);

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
}