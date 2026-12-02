using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class AnimalSpawner : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private Camera arCamera;

    [Header("Animal Prefabs")]
    [SerializeField] private List<GameObject> animalPrefabs = new List<GameObject>();

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 5f;
    [SerializeField] private int maxActiveAnimals = 3;
    [SerializeField] private float screenMargin = 0.15f;
    [SerializeField] private float spawnHeightOffset = 0f;

    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();

    private readonly List<GameObject> activeAnimals = new List<GameObject>();

    private float spawnTimer;

    private void Awake()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        if (raycastManager == null)
            raycastManager = FindObjectOfType<ARRaycastManager>();
    }
    private void Update()
    {
        activeAnimals.RemoveAll(animal => animal == null);

        if (arCamera == null || raycastManager == null)
            return;

        if (GetAvailablePrefabs().Count == 0)
            return;

        if (activeAnimals.Count >= maxActiveAnimals)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            TrySpawnAnimal();
            spawnTimer = 0f;
        }
    }
    private List<GameObject> GetAvailablePrefabs()
    {
        List<GameObject> available = new List<GameObject>();

        foreach (GameObject prefab in animalPrefabs)
        {
            if (prefab == null)
                continue;

            AnimalCatchable catchable = prefab.GetComponentInChildren<AnimalCatchable>();

            if (catchable == null)
                continue;

            if (!AnimalCollection.IsCaught(catchable.AnimalId))
                available.Add(prefab);
        }

        return available;
    }
    private void TrySpawnAnimal()
    {
        List<GameObject> available = GetAvailablePrefabs();

        if (available.Count == 0)
            return;

        float x = Random.Range(screenMargin, 1f - screenMargin);
        float y = Random.Range(screenMargin, 1f - screenMargin);

        Vector2 screenPosition = new Vector2(x * Screen.width, y * Screen.height);

        if (!raycastManager.Raycast(screenPosition, Hits, TrackableType.PlaneWithinPolygon))
        {
            return;
        }

        ARRaycastHit hit = Hits[0];

        GameObject prefab = available[Random.Range(0, available.Count)];

        Vector3 position = hit.pose.position + hit.pose.up * spawnHeightOffset;

        GameObject spawned = Instantiate(prefab, position, hit.pose.rotation);

        activeAnimals.Add(spawned);

        Debug.Log("Spawned animal: " + spawned.name);
    }
}