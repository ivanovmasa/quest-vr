using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeigthBoost : MonoBehaviour
{
    [SerializeField] private Transform cameraOffset;
    [Tooltip("Extra height in meters added on top of the player's real height.")]
    [SerializeField] private float extraHeight = 0.4f;

    private IEnumerator Start()
    {
        yield return null;
        SetExtraHeight(extraHeight);
    }

    public void SetExtraHeight(float meters)
    {
        extraHeight = meters;
        Vector3 position = cameraOffset.localPosition;
        position.y = extraHeight;
        cameraOffset.localPosition = position;
    }
}
