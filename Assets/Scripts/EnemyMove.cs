using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float MoveSpeed = 2.5f;
    [SerializeField] private float Range = 8f;

    private Rigidbody2D rb;
    private Vector2 movement;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(rb.position, target.position);

        if (distance <= Range)
        {
            movement.x = target.position.x - rb.position.x;
            movement.y = target.position.y - rb.position.y;

            movement = movement.normalized * MoveSpeed;
        }

        else
        {
            movement = new Vector2(0,0);
        }
    }

    // FixedUpdate is called once per fixed frame rate
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);
    }
}