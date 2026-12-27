using UnityEngine;

// // INHERITANCE: Moose derives from Animal
public class Moose : Animal
{
    [SerializeField] private int heavyReward = 5;

    protected override void Start()
    {
        Speed = 4f;
        base.Start();
    }

    // // POLYMORPHISM: Moose pay out a higher fixed score when full
    protected override void OnFullyFed()
    {

        PlayFullyFedSound();
        if (gameManager != null)
        {
            gameManager.AddScore(heavyReward);
        }

        Destroy(gameObject);
    }
}
