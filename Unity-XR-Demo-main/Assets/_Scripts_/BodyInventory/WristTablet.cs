using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WristTablet : MonoBehaviour
{
    [System.Serializable]
    private class WristAnchor
    {
        [Tooltip("A controller or hand object of this wrist.")]
        public Transform anchor;
        public Vector3 positionOffset;
        public Vector3 rotationOffset;
    }

    [Header("Wrists")]
    [SerializeField] private BodyAnchor body;
    [Tooltip("Used for right-handed players (tablet on the left wrist).")]
    [SerializeField] private WristAnchor[] leftWrist;
    [Tooltip("Used for left-handed players (tablet on the right wrist).")]
    [SerializeField] private WristAnchor[] rightWrist;

    [Header("Showing")]
    [SerializeField] private Transform head;
    [SerializeField] private GameObject screen;
    [Tooltip("How directly the screen must face the head to appear (1 = straight at it).")]
    [SerializeField, Range(0f, 1f)] private float showThreshold = 0.6f;
    [SerializeField, Range(0f, 1f)] private float hideThreshold = 0.4f;
    [Tooltip("Tick if the screen appears when turned AWAY from you.")]
    [SerializeField] private bool invertFacing = false;

    [Header("Pages")]
    [SerializeField] private GameObject[] pages;

    private int currentPage;
    private bool screenShown;

    private void Start()
    {
        ShowPage(0);
        SetScreenShown(false);
    }

    private void LateUpdate()
    {
        WristAnchor wrist = GetActiveWrist();
        if (wrist == null)
        {
            SetScreenShown(false);
            return;
        }

        transform.SetPositionAndRotation(
            wrist.anchor.TransformPoint(wrist.positionOffset),
            wrist.anchor.rotation * Quaternion.Euler(wrist.rotationOffset));

        UpdateVisibility();
    }

    private WristAnchor GetActiveWrist()
    {
        var candidates = body != null && body.LeftHanded ? rightWrist : leftWrist;
        foreach (var wrist in candidates)
        {
            if (wrist.anchor != null && wrist.anchor.gameObject.activeInHierarchy)
                return wrist;
        }
        return null;
    }

    private void UpdateVisibility()
    {
        Vector3 screenNormal = invertFacing ? transform.forward : -transform.forward;
        Vector3 toHead = (head.position - transform.position).normalized;
        float facing = Vector3.Dot(screenNormal, toHead);

        if (!screenShown && facing > showThreshold) SetScreenShown(true);
        else if (screenShown && facing < hideThreshold) SetScreenShown(false);
    }

    private void SetScreenShown(bool shown)
    {
        screenShown = shown;
        screen.SetActive(shown);
    }

    public void NextPage() => ShowPage((currentPage + 1) % pages.Length);
    public void PreviousPage() => ShowPage((currentPage - 1 + pages.Length) % pages.Length);

    private void ShowPage(int index)
    {
        currentPage = index;
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == currentPage);
    }
}
