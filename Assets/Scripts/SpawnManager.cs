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

    void Start() {
     InvokeRepeating("spawnRandomAnimal", startDelay, spawnInterval); }

    // Update is called once per frame
    void Update()
    {  

 
        
    }

void spawnRandomAnimal() {
   Vector3 spawnPos= new Vector3(Random.Range(-spawnRangeX,spawnRangeX), 0, spawnPosZ);
int animalIndex = Random.Range(0, animalPrefabs.Length);
Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation); 
}

}
