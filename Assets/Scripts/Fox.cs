using UnityEngine;

// // INHERITANCE: Fox derives from Animal
public class Fox : Animal
{
    [SerializeField] private float speedBoostOnFeed = 1.25f;

    protected override void Start()
    {
        Speed = 2f;
        base.Start();
    }

    // // POLYMORPHISM: Foxes react visually when fed before reaching full
    public override void FeedAnimal(int amount)
    {
        base.FeedAnimal(amount);

        if (CurrentFedAmount < amountToBeFed)
        {
            transform.localScale *= 1.03f;
            transform.Translate(Vector3.forward * speedBoostOnFeed * Time.deltaTime);
        }
    }

    // // POLYMORPHISM: Foxes grant a small life-recovery bonus when full
    protected override void OnFullyFed()
    {
        PlayFullyFedSound();
        if (gameManager != null)
        {
            gameManager.AddScore(amountToBeFed + 1);
            gameManager.AddLives(1);
        }

        Destroy(gameObject);
    }
}
