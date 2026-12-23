using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectCollisions: MonoBehaviour
{
  

    // Track if THIS specific object has already registered a collision
    private bool hasTriggered = false;

 private GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();   
    }

    private void OnTriggerEnter(Collider other)
    {
   
        if (hasTriggered) return;

        if (other.CompareTag("Player"))
        {
            hasTriggered = true; 
           gameManager.AddLives(-1);
           Destroy(gameObject);
        
        }  // Checks if THIS object is Food AND the OTHER object is an Animal
else if (gameObject.CompareTag("Food") && other.CompareTag("Animal"))
{
    // gameManager.AddScore(5);
   other.GetComponent<AnimalHunger>().FeedAnimal(1);

    Destroy(gameObject);       // Destroy Food
  //  Destroy(other.gameObject); // Destroy Animal
}
}

}