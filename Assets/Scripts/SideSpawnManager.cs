using UnityEngine;

public class SideSpawnManager : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    private float zRangeMin = -8f;
    private float zRangeMax = 4f;

    // Spawn X positions for Left and Right sides
    private float xRangeLeft = -22f;
    private float xRangeRight = 24f;

    private float startEDelay = 2f;
    private float spawnEInterval = 5f;

    void Start()
    {
        InvokeRepeating("spawnRandomEnemy", startEDelay, spawnEInterval);
    }

    void spawnRandomEnemy()
    {
        // 1. Pick a random prefab
        int enemyIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedPrefab = enemyPrefabs[enemyIndex];

        // 2. Randomly decide whether to spawn on the Left (0) or Right (1) side
        bool spawnOnLeft = Random.Range(0, 2) == 0;

        // 3. Set the spawn position based on the chosen side
        float spawnX = spawnOnLeft ? xRangeLeft : xRangeRight;
        Vector3 spawnPos = new Vector3(spawnX, 0, Random.Range(zRangeMin, zRangeMax));

        // 4. Set rotation: Left side faces right (90 degrees Y), Right side faces left (-90 degrees Y)
        Quaternion spawnRotation = spawnOnLeft 
            ? Quaternion.Euler(0, 90, 0)   // Facing Right
            : Quaternion.Euler(0, -90, 0);  // Facing Left

        // 5. Instantiate the enemy with the correct position and rotation
        Instantiate(selectedPrefab, spawnPos, spawnRotation);
    }
}
