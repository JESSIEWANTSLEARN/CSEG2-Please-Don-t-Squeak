using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 3.5f;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right (-1, 0, or 1)
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down (-1, 0, or 1)

        Vector2 direction = new Vector2(moveX, moveY).normalized;
        rb.linearVelocity = direction * speed;
    }
}
