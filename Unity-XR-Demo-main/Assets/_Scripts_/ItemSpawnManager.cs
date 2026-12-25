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

    private readonly HashSet<Transform> usedPoints = new HashSet<Transform>();

    private void Start()
    {
        SpawnPowerCells();
        SpawnPipes();
    }

    private void SpawnPowerCells()
    {
        foreach (var room in rooms)
        {
            List<Transform> freePoints = GetFreePoints(room.locations);
            if (freePoints.Count == 0)
            {
                Debug.LogWarning($"No free spawn point for the power cell in {room.locations.name}.", this);
                continue;
            }

            Place(room.powerCell, freePoints[Random.Range(0, freePoints.Count)]);
        }
    }

    private void SpawnPipes()
    {
        var freePoints = new List<Transform>();
        foreach (var room in rooms)
            freePoints.AddRange(GetFreePoints(room.locations));

        Debug.Log($"SpawnPipes: {pipes.Length} pipes, {freePoints.Count} free points", this);

        Shuffle(freePoints);

        if (freePoints.Count < pipes.Length)
            Debug.LogWarning($"Only {freePoints.Count} free points for {pipes.Length} pipes.", this);

        int count = Mathf.Min(pipes.Length, freePoints.Count);
        for (int i = 0; i < count; i++)
            Place(pipes[i], freePoints[i]);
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

    private void Place(GameObject item, Transform point)
    {
        usedPoints.Add(point);

        if (item.TryGetComponent(out Rigidbody rb))
        {
            rb.position = point.position;
            rb.rotation = point.rotation;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        item.transform.SetPositionAndRotation(point.position, point.rotation);
        Debug.Log($"Placed {item.name} at {point.name} ({point.position})", item);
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