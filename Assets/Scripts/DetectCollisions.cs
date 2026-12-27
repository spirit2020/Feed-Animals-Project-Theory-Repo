using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip feedClip;
    [SerializeField] [Range(0f, 1f)] private float feedVolume = 0.8f;

    [SerializeField] private AudioClip oufClip;

    // Track if THIS specific object has already registered a collision
    private bool hasTriggered = false;
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameManager.Instance != null
            ? GameManager.Instance
            : GameObject.Find("GameManager")?.GetComponent<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        // Only subtract lives if a non-Food object (like an enemy/animal) hits the Player
        if (!gameObject.CompareTag("Food") && other.CompareTag("Player"))
        {
            hasTriggered = true;
            if (gameManager != null)
            {
                gameManager.AddLives(-1);
                PlayOufSound(other.transform.position);
            }
            Destroy(gameObject);
        }
        else if (gameObject.CompareTag("Food") && other.CompareTag("Animal"))
        {
            hasTriggered = true;
            Animal animal = other.GetComponentInParent<Animal>();
            if (animal != null)
            {
                animal.FeedAnimal(1);
                PlayFeedSound(other.transform.position);
            }
            Destroy(gameObject);
        }
    }

    private void PlayFeedSound(Vector3 position)
    {
        if (feedClip != null)
        {
            Play2DSound(feedClip, position, feedVolume, "FeedSound");
        }
    }

      private void PlayOufSound(Vector3 position)
    {
        if (oufClip != null)
        {
            Play2DSound(oufClip, position, feedVolume, "FeedSound");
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