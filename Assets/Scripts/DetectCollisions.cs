using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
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
        }
        Destroy(gameObject);
    }
}
}