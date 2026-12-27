using UnityEngine;

// // INHERITANCE: Cow derives from Animal
public class Cow : Animal
{
    [SerializeField] private int graceBonus = 3;

    protected override void Start()
    {
        Speed = 2f;
        base.Start();
    }

     // POLYMORPHISM: Deer grant a bonus and slight delay before destruction
    protected override void OnFullyFed()
    {
        PlayFullyFedSound();
        if (gameManager != null)
        {
            gameManager.AddScore(graceBonus);
        }

        Destroy(gameObject);
    }
}
