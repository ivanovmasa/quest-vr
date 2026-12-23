using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(TeleportationAnchor))]
public class TeleportAnchorOutline : MonoBehaviour
{
    [SerializeField] private Outline markerOutline;

    private TeleportationAnchor anchor;

    private void Awake()
    {
        anchor = GetComponent<TeleportationAnchor>();
        markerOutline.enabled = false;
    }

    private void OnEnable()
    {
        anchor.hoverEntered.AddListener(OnHoverEntered);
        anchor.hoverExited.AddListener(OnHoverExited);
    }

    private void OnDisable()
    {
        anchor.hoverEntered.RemoveListener(OnHoverEntered);
        anchor.hoverExited.RemoveListener(OnHoverExited);
        markerOutline.enabled = false;
    }

    private void OnHoverEntered(HoverEnterEventArgs args)
    {
        markerOutline.enabled = true;
    }

    private void OnHoverExited(HoverExitEventArgs args)
    {
        if (!anchor.isHovered)
            markerOutline.enabled = false;
    }
}
