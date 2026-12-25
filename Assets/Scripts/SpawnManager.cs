using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    [Header("Animal Spawning")]
    [SerializeField] private GameObject[] animalPrefabs;
    [SerializeField] private float spawnRangeX = 18f;
    [SerializeField] private float spawnPosZ = 32f;
    [SerializeField] private float startDelay = 2f;
    [SerializeField] private float spawnInterval = 2f;

    [Header("Enemy Spawning")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float zRangeMin = -8f;
    [SerializeField] private float zRangeMax = 4f;
    [SerializeField] private float xRangeLeft = -22f;
    [SerializeField] private float xRangeRight = 24f;
    [SerializeField] private float startEDelay = 2f;
    [SerializeField] private float spawnEInterval = 5f;

    public InputAction spawnAction;

    // // ENCAPSULATION: Tracks active spawn state internally
    public bool IsSpawning { get; private set; }

    private void Start()
    {
        StartSpawning();
    }

    // // ABSTRACTION: Starts both repeating spawn loops cleanly
    public void StartSpawning()
    {
        if (IsSpawning) return;

        IsSpawning = true;
        InvokeRepeating(nameof(SpawnRandomAnimal), startDelay, spawnInterval);
        InvokeRepeating(nameof(SpawnRandomEnemy), startEDelay, spawnEInterval);
    }

    // // ABSTRACTION: Stops all scheduled spawns on Game Over or scene teardown
    public void StopSpawning()
    {
        IsSpawning = false;
        CancelInvoke(nameof(SpawnRandomAnimal));
        CancelInvoke(nameof(SpawnRandomEnemy));
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    private void SpawnRandomAnimal()
    {
        if (!CanSpawn(animalPrefabs)) return;

        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0f, spawnPosZ);
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
    }

    private void SpawnRandomEnemy()
    {
        if (!CanSpawn(enemyPrefabs)) return;

        // 1. Pick a random prefab
        int enemyIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedPrefab = enemyPrefabs[enemyIndex];

        // 2. Randomly decide whether to spawn on the Left (0) or Right (1) side
        bool spawnOnLeft = Random.Range(0, 2) == 0;

        // 3. Set the spawn position based on the chosen side
        float spawnX = spawnOnLeft ? xRangeLeft : xRangeRight;
        Vector3 spawnPos = new Vector3(spawnX, 0f, Random.Range(zRangeMin, zRangeMax));

        // 4. Set rotation: Left side faces right (90 degrees Y), Right side faces left (-90 degrees Y)
        Quaternion spawnRotation = spawnOnLeft
            ? Quaternion.Euler(0f, 90f, 0f)   // Facing Right
            : Quaternion.Euler(0f, -90f, 0f);  // Facing Left

        // 5. Instantiate the enemy with the correct position and rotation
        Instantiate(selectedPrefab, spawnPos, spawnRotation);
    }

    private bool CanSpawn(GameObject[] prefabs)
    {
        if (!IsSpawning) return false;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return false;
        return prefabs != null && prefabs.Length > 0;
    }
}