using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRBaseInteractable))]
public class InteractableOutline : MonoBehaviour
{
    [Tooltip("Outline to show. Leave empty to use (or add) one on this object.")]
    [SerializeField] private Outline outline;
    [Tooltip("Hide the outline while the player is holding the object.")]
    [SerializeField] private bool hideWhileHeld = true;

    private XRBaseInteractable interactable;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();

        if (outline == null) outline = GetComponent<Outline>();
        if (outline == null) outline = gameObject.AddComponent<Outline>();

        outline.enabled = false;
    }

    private void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnInteractionChanged);
        interactable.hoverExited.AddListener(OnInteractionChanged);
        interactable.selectEntered.AddListener(OnInteractionChanged);
        interactable.selectExited.AddListener(OnInteractionChanged);
    }

    private void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnInteractionChanged);
        interactable.hoverExited.RemoveListener(OnInteractionChanged);
        interactable.selectEntered.RemoveListener(OnInteractionChanged);
        interactable.selectExited.RemoveListener(OnInteractionChanged);
        outline.enabled = false;
    }

    private void OnInteractionChanged(BaseInteractionEventArgs args)
    {
        outline.enabled = IsHoveredByPlayer() && !(hideWhileHeld && IsHeldByPlayer());
    }

    private bool IsHoveredByPlayer()
    {
        foreach (var interactor in interactable.interactorsHovering)
            if (interactor is not XRSocketInteractor) return true;
        return false;
    }
    private bool IsHeldByPlayer()
    {
        if (interactable is not XRGrabInteractable) return false;

        foreach (var interactor in interactable.interactorsSelecting)
            if (interactor is not XRSocketInteractor) return true;
        return false;
    }
}
