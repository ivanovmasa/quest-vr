using System.Collections.Generic;
using UnityEngine;

public class ItemSpawnManager : MonoBehaviour
{
    [System.Serializable]
    private class RoomSpawn
    {
        [Tooltip("Parent object whose children are this room's spawn points.")]
        public Transform locations;
        [Tooltip("The power cell that spawns somewhere in this room.")]
        public GameObject powerCell;
    }

    [SerializeField] private RoomSpawn[] rooms;
    [Tooltip("Pipes are placed at random free points across all rooms.")]
    [SerializeField] private GameObject[] pipes;

    [Header("Fit Check")]
    [Tooltip("What counts as an obstacle when checking if an item fits.")]
    [SerializeField] private LayerMask obstacleLayers = ~0;
    [Tooltip("Shrinks the checked box slightly, so just touching a surface isn't an overlap.")]
    [SerializeField] private float skin = 0.02f;

    private static readonly float[] yawAngles = { 0f, 90f, 180f, 270f };

    private readonly HashSet<Transform> usedPoints = new HashSet<Transform>();
    private readonly Collider[] overlapResults = new Collider[32];

    private void Start()
    {
        SpawnPowerCells();
        SpawnPipes();
    }

    private void SpawnPowerCells()
    {
        foreach (var room in rooms)
        {
            if (room.locations == null || room.powerCell == null) continue;

            List<Transform> freePoints = GetFreePoints(room.locations);
            Shuffle(freePoints);

            if (!TryPlaceAtAny(room.powerCell, freePoints))
                Debug.LogWarning($"No spot fits the power cell in {room.locations.name}.", this);
        }
    }

    private void SpawnPipes()
    {
        foreach (var pipe in pipes)
        {
            var freePoints = new List<Transform>();
            foreach (var room in rooms)
                if (room.locations != null) freePoints.AddRange(GetFreePoints(room.locations));
            Shuffle(freePoints);

            if (!TryPlaceAtAny(pipe, freePoints))
                Debug.LogWarning($"No free spot fits {pipe.name}.", this);
        }
    }

    private bool TryPlaceAtAny(GameObject item, List<Transform> points)
    {
        foreach (var point in points)
        {
            if (TryPlaceFitting(item, point))
                return true;
        }
        return false;
    }

    private bool TryPlaceFitting(GameObject item, Transform point)
    {
        Collider[] colliders = item.GetComponentsInChildren<Collider>();

        foreach (float yaw in yawAngles)
        {
            Quaternion rotation = point.rotation * Quaternion.Euler(0f, yaw, 0f);
            MoveItem(item, point.position, rotation);

            if (Fits(item, colliders))
            {
                usedPoints.Add(point);
                return true;
            }
        }
        return false;
    }

    private bool Fits(GameObject item, Collider[] colliders)
    {
        Physics.SyncTransforms();

        foreach (var col in colliders)
        {
            if (col.isTrigger) continue;

            Bounds bounds = col.bounds;
            Vector3 halfExtents = Vector3.Max(bounds.extents - Vector3.one * skin, Vector3.zero);

            int hits = Physics.OverlapBoxNonAlloc(bounds.center, halfExtents, overlapResults,
                Quaternion.identity, obstacleLayers, QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hits; i++)
            {
                if (overlapResults[i].transform.IsChildOf(item.transform)) continue;
                return false;
            }
        }
        return true;
    }

    private List<Transform> GetFreePoints(Transform locations)
    {
        var freePoints = new List<Transform>();
        foreach (Transform point in locations)
        {
            if (!usedPoints.Contains(point))
                freePoints.Add(point);
        }
        return freePoints;
    }

    private void MoveItem(GameObject item, Vector3 position, Quaternion rotation)
    {
        if (item.TryGetComponent(out Rigidbody rb))
        {
            rb.position = position;
            rb.rotation = rotation;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        item.transform.SetPositionAndRotation(position, rotation);
    }

    private void Shuffle(List<Transform> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}