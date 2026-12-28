using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionComplete : MonoBehaviour
{
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Transform head;
    [SerializeField] private float distance = 1.5f;
    [SerializeField] private float showDelay = 3f;
    [SerializeField] private MonoBehaviour locomotionSystem;

    private void Awake() => panelRoot.SetActive(false);
    public void Show() => Invoke(nameof(ShowNow), showDelay);

    private void ShowNow()
    {
        Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up).normalized;
        panelRoot.transform.position = head.position + forward * distance;
        panelRoot.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        panelRoot.SetActive(true);

        if (locomotionSystem != null)
            locomotionSystem.gameObject.SetActive(false);
    }

    public void ExitGame()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
