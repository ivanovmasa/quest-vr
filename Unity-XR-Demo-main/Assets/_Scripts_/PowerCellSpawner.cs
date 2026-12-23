using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerCellSpawner : MonoBehaviour
{
    [SerializeField] private GameObject roomLocations;
    [SerializeField] private GameObject collectable;
    private GameObject spawnPoint;

    // Start is called before the first frame update
    void Start()
    {
        SpawnCollectables();
    }

    private void SpawnCollectables()
    {
        GetRandomSpawnPoint();

        if (collectable.TryGetComponent(out Rigidbody rb))
        {
            rb.position = spawnPoint.transform.position;
            rb.rotation = spawnPoint.transform.rotation;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        collectable.transform.SetPositionAndRotation(spawnPoint.transform.position, spawnPoint.transform.rotation);
    }

    private void GetRandomSpawnPoint()
    {
        var random = new System.Random();
        spawnPoint = roomLocations.transform.GetChild(random.Next(0, roomLocations.transform.childCount)).gameObject;
    }
}
