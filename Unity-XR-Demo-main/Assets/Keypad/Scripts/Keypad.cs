using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

namespace NavKeypad
{
    public class Keypad : MonoBehaviour
    {
        [Header("Events")]
        [SerializeField] private UnityEvent onAccessGranted;
        [SerializeField] private UnityEvent onAccessDenied;
        [Header("Combination Code (9 Numbers Max)")]
        [SerializeField] private int keypadCombo = 12345;

        [Header("Random Code")]
        [SerializeField] private bool randomizeCode = true;
        [Tooltip("Cells in code order: first digit, second digit...")]
        [SerializeField] private CellDigit[] cells;

        public UnityEvent OnAccessGranted => onAccessGranted;
        public UnityEvent OnAccessDenied => onAccessDenied;

        [Header("Settings")]
        [SerializeField] private string accessGrantedText = "Granted";
        [SerializeField] private string accessDeniedText = "Denied";
        [SerializeField] private string accessErrorText = "Fill box";

        [Header("Visuals")]
        [SerializeField] private float displayResultTime = 1f;
        [Range(0, 5)]
        [SerializeField] private float screenIntensity = 2.5f;
        [Header("Colors")]
        [SerializeField] private Color screenNormalColor = new Color(0.98f, 0.50f, 0.032f, 1f); //orangy
        [SerializeField] private Color screenDeniedColor = new Color(1f, 0f, 0f, 1f); //red
        [SerializeField] private Color screenGrantedColor = new Color(0f, 0.62f, 0.07f); //greenish
        [SerializeField] private Color screenErrorColor = new Color(0f, 0.75f, 1f);            // cyan

        [Header("Power Cell Slots")]
        [Tooltip("The sockets in the box that the power cells go into.")]
        [SerializeField] private XRSocketInteractor[] cellSlots;
        [Tooltip("Only objects with this tag count as power cells.")]
        [SerializeField] private string powerCellTag = "Collectable";

        [Header("SoundFx")]
        [SerializeField] private AudioClip buttonClickedSfx;
        [SerializeField] private AudioClip accessDeniedSfx;
        [SerializeField] private AudioClip accessGrantedSfx;
        [Header("Component References")]
        [SerializeField] private Renderer panelMesh;
        [SerializeField] private TMP_Text keypadDisplayText;
        [SerializeField] private AudioSource audioSource;

        [Header("Pipes")]
        [Tooltip("The pipe slots; a pipe counts as connected once it's locked with the wrench.")]
        [SerializeField] private PipeLock[] pipeLocks;
        [SerializeField] private string pipesMissingText = "Fix pipes";
        [SerializeField] private Color screenPipesColor = new Color(1f, 0.85f, 0f);   // yellow


        private string currentInput;
        private bool displayingResult = false;
        private bool accessWasGranted = false;

        private void Awake()
        {
            if (randomizeCode && cells.Length > 0)
            {
                int code = 0;
                for (int i = 0; i < cells.Length; i++)
                {
                    // first digit 1-9 so the code never starts with 0
                    int digit = i == 0 ? UnityEngine.Random.Range(1, 10) : UnityEngine.Random.Range(0, 10);
                    cells[i].SetDigit(digit);
                    code = code * 10 + digit;
                }
                keypadCombo = code;
            }

            ClearInput();
            panelMesh.material.SetVector("_EmissionColor", screenNormalColor * screenIntensity);
        }

        private int CountCellsInSlots()
        {
            int count = 0;
            foreach (var slot in cellSlots)
            {
                if (!slot.hasSelection) continue;

                var heldObject = slot.firstInteractableSelected.transform;
                if (heldObject.CompareTag(powerCellTag))
                    count++;
            }
            return count;
        }

        private bool AllCellsInPlace() => cellSlots.Length > 0 && CountCellsInSlots() >= cellSlots.Length;

        //Gets value from pressedbutton
        public void AddInput(string input)
        {
            audioSource.PlayOneShot(buttonClickedSfx);
            if (displayingResult || accessWasGranted) return;
            switch (input)
            {
                case "enter":
                    CheckCombo();
                    break;
                default:
                    if (currentInput != null && currentInput.Length == 9) // 9 max passcode size 
                    {
                        return;
                    }
                    currentInput += input;
                    keypadDisplayText.text = currentInput;
                    break;
            }

        }
        public void CheckCombo()
        {
            if (int.TryParse(currentInput, out var currentKombo))
            {
                bool granted = currentKombo == keypadCombo && AllCellsInPlace() && AllPipesConnected();
                if (!displayingResult)
                {
                    StartCoroutine(DisplayResultRoutine(granted));
                }
            }
            else
            {
                Debug.LogWarning("Couldn't process input for some reason..");
            }

        }

        //mainly for animations 
        private IEnumerator DisplayResultRoutine(bool granted)
        {
            displayingResult = true;


            if (!AllCellsInPlace())
                EmptyBox();
            else if (!AllPipesConnected())
                PipesNotConnected();
            else if (granted) AccessGranted();
            else AccessDenied();

            yield return new WaitForSeconds(displayResultTime);
            displayingResult = false;
            if (granted) yield break;
            ClearInput();
            panelMesh.material.SetVector("_EmissionColor", screenNormalColor * screenIntensity);

        }

        private void AccessDenied()
        {
            keypadDisplayText.text = accessDeniedText;
            onAccessDenied?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenDeniedColor * screenIntensity);
            audioSource.PlayOneShot(accessDeniedSfx);
        }


        private void EmptyBox()
        {
            keypadDisplayText.text = accessErrorText;
            onAccessDenied?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenErrorColor * screenIntensity);
            audioSource.PlayOneShot(accessDeniedSfx);
        }

        private void ClearInput()
        {
            currentInput = "";
            keypadDisplayText.text = currentInput;
        }

        private void AccessGranted()
        {
            accessWasGranted = true;
            keypadDisplayText.text = accessGrantedText;
            onAccessGranted?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenGrantedColor * screenIntensity);
            audioSource.PlayOneShot(accessGrantedSfx);
        }

        private bool AllPipesConnected()
        {
            foreach (var pipeLock in pipeLocks)
            {
                if (pipeLock == null || !pipeLock.IsConnected) return false;
            }
            return true;
        }

        private void PipesNotConnected()
        {
            keypadDisplayText.text = pipesMissingText;
            onAccessDenied?.Invoke();
            panelMesh.material.SetVector("_EmissionColor", screenPipesColor * screenIntensity);
            audioSource.PlayOneShot(accessDeniedSfx);
        }

    }
}