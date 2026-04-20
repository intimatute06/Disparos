using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Movimiento horizontal")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float moveDistance = 4f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private int direction = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        startPosition = rb.position;
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);

        if (rb.position.x >= startPosition.x + moveDistance)
        {
            direction = -1;
        }
        else if (rb.position.x <= startPosition.x - moveDistance)
        {
            direction = 1;
        }
    }
}