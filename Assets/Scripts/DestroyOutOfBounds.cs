using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour {


     private float topBound = 36;
     private float lowerBound = -15;
     private GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();   
    }

    // Update is called once per frame
    void Update() {

    if (transform.position.z > topBound) {
      Destroy(gameObject); 
     }
           else if (transform.position.z < lowerBound) {
           Destroy(gameObject); 
         //  Debug.Log("Game Over!!!");
          // Deduct 1 life via GameManager
            gameManager.AddLives(-1);
                  } 
        
    

if (transform.position.x < -22){
Destroy(gameObject); 
 gameManager.AddLives(-1);

} else if (transform.position.x > 25){ Destroy(gameObject); 
      gameManager.AddLives(-1);
}
}
}

