using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour {
   
     [Header("Audio")]
    [SerializeField] private AudioClip missedAnimalClip;
    [SerializeField] [Range(0f, 1f)] private float feedVolume = 0.8f;

    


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
            PlayMissedAnimalSound(transform.position);
           Destroy(gameObject); 
         //  Debug.Log("Game Over!!!");
          // Deduct 1 life via GameManager
          
            gameManager.AddLives(-1);


                  } 
        
    

if (transform.position.x < -22){
      PlayMissedAnimalSound(transform.position);
Destroy(gameObject); 
 gameManager.AddLives(-1);

} else if (transform.position.x > 25){ PlayMissedAnimalSound(transform.position);Destroy(gameObject); 
      gameManager.AddLives(-1);

}
}

 private void PlayMissedAnimalSound(Vector3 position)
    {
        if (missedAnimalClip != null)
        {
            Play2DSound(missedAnimalClip, position, feedVolume, "FeedSound");
        }
    }



    // Helper method to spawn a temporary 2D audio source that ignores camera/distance drop-off
    private void Play2DSound(AudioClip clip, Vector3 position, float volume, string objectName)
    {
        GameObject audioObj = new GameObject(objectName);
        audioObj.transform.position = position;
        AudioSource audioSource = audioObj.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f; // 0f = 2D sound (consistent volume everywhere)
        audioSource.Play();
        Destroy(audioObj, clip.length);
    }
}

