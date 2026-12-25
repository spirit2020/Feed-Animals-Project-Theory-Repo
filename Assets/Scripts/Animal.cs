using UnityEngine;
using UnityEngine.UI;

// // INHERITANCE: Base class combining hunger UI, Game Over cleanup, and movement
public class Animal : MonoBehaviour
{
    [Header("Hunger & UI")]
    [SerializeField] protected Slider hungerSlider;
    [SerializeField] protected int amountToBeFed = 3;

    [Header("Movement")]
    // // ENCAPSULATION: Backing fields protect speed and feeding state from invalid edits
    [SerializeField] private float speed = 4.0f;

    public float Speed
    {
        get => speed;
        protected set => speed = Mathf.Max(0f, value);
    }

    private int currentFedAmount;
    public int CurrentFedAmount
    {
        get => currentFedAmount;
        protected set => currentFedAmount = Mathf.Clamp(value, 0, amountToBeFed);
    }

    protected GameManager gameManager;

    protected virtual void Start()
    {
        if (hungerSlider != null)
        {
            hungerSlider.maxValue = amountToBeFed;
            hungerSlider.value = 0;
            if (hungerSlider.fillRect != null)
            {
                hungerSlider.fillRect.gameObject.SetActive(false);
            }
        }

        gameManager = GameManager.Instance != null
            ? GameManager.Instance
            : GameObject.Find("GameManager")?.GetComponent<GameManager>();
    }

    // // ABSTRACTION: Centralizes per-frame movement and Game Over guard
    protected virtual void Update()
    {
        if (IsGameOver()) return;

        Move();
    }

    // // POLYMORPHISM: Subclasses can override movement direction or behavior
    protected virtual void Move()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * Speed);
    }

    // // POLYMORPHISM (Overriding): Subclasses can customize feeding logic
    public virtual void FeedAnimal(int amount)
    {
        CurrentFedAmount += amount;
        RefreshSlider();

        if (CurrentFedAmount >= amountToBeFed)
        {
            OnFullyFed();
        }
    }

    // // POLYMORPHISM (Overloading): Default feed amount of 1
    public void FeedAnimal()
    {
        FeedAnimal(1);
    }

    protected void RefreshSlider()
    {
        if (hungerSlider == null) return;

        if (hungerSlider.fillRect != null)
        {
            hungerSlider.fillRect.gameObject.SetActive(true);
        }
        hungerSlider.value = CurrentFedAmount;
    }

    protected virtual void OnFullyFed()
    {
        if (gameManager != null)
        {
            gameManager.AddScore(amountToBeFed);
        }

        Destroy(gameObject, 0.1f);
    }

    private bool IsGameOver()
    {
        return GameManager.Instance != null && GameManager.Instance.IsGameOver;
    }
}