using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
     public GameObject[] animalPrefabs;
     public InputAction spawnAction;
     private float spawnRangeX = 18;
     private float spawnPosZ = 32;
    
   private float startDelay = 2;
   private float spawnInterval = 2f;
   public GameObject[] enemyPrefabs;

    private float zRangeMin = -8f;
    private float zRangeMax = 4f;

    // Spawn X positions for Left and Right sides
    private float xRangeLeft = -22f;
    private float xRangeRight = 24f;

    private float startEDelay = 2f;
    private float spawnEInterval = 5f;

    void Start() {
     InvokeRepeating("spawnRandomAnimal", startDelay, spawnInterval); 
         InvokeRepeating("spawnRandomEnemy", startEDelay, spawnEInterval);
         }

    // Update is called once per frame
    void Update()
    {  

 
        
    }

void spawnRandomAnimal() {
   Vector3 spawnPos= new Vector3(Random.Range(-spawnRangeX,spawnRangeX), 0, spawnPosZ);
int animalIndex = Random.Range(0, animalPrefabs.Length);
Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation); 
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