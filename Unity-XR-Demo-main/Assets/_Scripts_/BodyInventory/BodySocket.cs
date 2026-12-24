using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodySocket : MonoBehaviour
{
    [Tooltip("Height as a fraction of eye height (belt ~0.55, chest ~0.75, shoulder ~0.88).")]
    [SerializeField, Range(0f, 1.2f)] private float heightFraction = 0.55f;
    [Tooltip("Left/right from the body's center (positive = right).")]
    [SerializeField] private float sideOffset = 0.2f;
    [Tooltip("Forward/back from the body's center (negative = behind).")]
    [SerializeField] private float forwardOffset = 0f;
    [Tooltip("Swap sides for left-handed players.")]
    [SerializeField] private bool mirrorForLeftHanded = true;

    public void Place(float eyeHeight, bool leftHanded)
    {
        float side = leftHanded && mirrorForLeftHanded ? -sideOffset : sideOffset;
        transform.localPosition = new Vector3(side, eyeHeight * heightFraction, forwardOffset);
    }
}
