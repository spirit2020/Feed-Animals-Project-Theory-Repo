using UnityEngine;

public class MoveForward : MonoBehaviour
{
    // // ENCAPSULATION: Validates speed so movement cannot use a negative value
    [SerializeField] private float speed = 40.0f;

    public float Speed
    {
        get => speed;
        private set => speed = Mathf.Max(0f, value);
    }

    // // ABSTRACTION: Centralizes forward movement and Game Over pause check
    private void Update()
    {
        if (IsGameOver()) return;

        Move();
    }

    private bool IsGameOver()
    {
        return GameManager.Instance != null && GameManager.Instance.IsGameOver;
    }

    private void Move()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * Speed);
    }
}
