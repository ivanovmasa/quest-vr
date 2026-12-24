using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BodyAnchor : MonoBehaviour
{
    private const string EyeHeightKey = "EyeHeight";
    private const string LeftHandedKey = "LeftHanded";

    [SerializeField] private Transform head;
    [Tooltip("Used until the player calibrates.")]
    [SerializeField] private float defaultEyeHeight = 1.65f;
    [Tooltip("How quickly the body turns to face where the head is facing.")]
    [SerializeField] private float yawFollowSpeed = 3f;
    [Tooltip("How far behind the eyes the body's center is (the neck).")]
    [SerializeField] private float neckOffset = 0.1f;

    private BodySocket[] slots;
    private float yaw;

    public float EyeHeight { get; private set; }
    public bool LeftHanded { get; private set; }

    private void Awake()
    {
        slots = GetComponentsInChildren<BodySocket>(true);
        EyeHeight = PlayerPrefs.GetFloat(EyeHeightKey, defaultEyeHeight);
        LeftHanded = PlayerPrefs.GetInt(LeftHandedKey, 0) == 1;
    }

    private void Start()
    {
        yaw = GetHeadYaw();
    }

    private void LateUpdate()
    {
        yaw = Mathf.LerpAngle(yaw, GetHeadYaw(), yawFollowSpeed * Time.deltaTime);
        Quaternion bodyRotation = Quaternion.Euler(0f, yaw, 0f);

        Vector3 headPosition = head.localPosition;
        Vector3 bodyPosition = new Vector3(headPosition.x, 0f, headPosition.z) - bodyRotation * Vector3.forward * neckOffset;

        transform.SetLocalPositionAndRotation(bodyPosition, bodyRotation);
        foreach (var slot in slots)
            slot.Place(EyeHeight, LeftHanded);
    }

    private float GetHeadYaw()
    {
        Vector3 forward = head.localRotation * Vector3.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f) return yaw;
        return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
    }

    public void Calibrate()
    {
        EyeHeight = head.localPosition.y;
        PlayerPrefs.SetFloat(EyeHeightKey, EyeHeight);
        PlayerPrefs.Save();
    }

    public void SetLeftHanded(bool leftHanded)
    {
        LeftHanded = leftHanded;
        PlayerPrefs.SetInt(LeftHandedKey, leftHanded ? 1 : 0);
        PlayerPrefs.Save();
    }
}
