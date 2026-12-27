using UnityEngine;

// // INHERITANCE: Dog derives from Animal
public class Dog : Animal
{
    [SerializeField] private int bonusPoints = 2;

    protected override void Start()
    {
        Speed = 3f;
        base.Start();
    }

    // // POLYMORPHISM: Dogs award bonus points when fully fed
    protected override void OnFullyFed()
    {

        PlayFullyFedSound();
        if (gameManager != null)
        {
            gameManager.AddScore(amountToBeFed + bonusPoints);
        }

        Destroy(gameObject);
    }
}
