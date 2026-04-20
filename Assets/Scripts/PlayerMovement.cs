using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float speed = 6f;

    private Rigidbody2D rb;
    private float inputX;
    private float inputY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        LeerInput();
    }

    void FixedUpdate()
    {
        Mover();
    }

    void LeerInput()
    {
        inputX = Input.GetAxisRaw("Horizontal"); // A / D
        inputY = Input.GetAxisRaw("Vertical");   // W / S
    }

    void Mover()
    {
        Vector2 direccion = new Vector2(inputX, inputY).normalized;
        rb.linearVelocity = direccion * speed;
    }
}