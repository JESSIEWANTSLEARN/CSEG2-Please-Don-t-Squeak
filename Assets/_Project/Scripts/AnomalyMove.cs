using UnityEngine;

public class AnomalyMove : MonoBehaviour
{

    public Transform player;
    public float chaseSpeed = 2.8f;
    public float detectionRange = 8f;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(rb.position, player.position);
        if (distance <= detectionRange)
        {
            Vector2 direction = ((Vector2)player.position - rb.position).normalized;
            rb.MovePosition(rb.position + direction * chaseSpeed * Time.fixedDeltaTime);
        }
    }
}
