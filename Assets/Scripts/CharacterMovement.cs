using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;           // Velocidad del jugador
    private Rigidbody2D rb;            // Referencia al Rigidbody2D
    private Vector2 movement;          // Movimiento

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Obtiene el Rigidbody2D del jugador
    }

    void Update()
    {
        // Detectar las teclas A/D o flechas izquierda/derecha
        movement.x = Input.GetAxisRaw("Horizontal");

        // Detectar las teclas W/S o flechas arriba/abajo (si quieres moverte en Y)
        movement.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        // Mover al jugador usando física 2D
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}

