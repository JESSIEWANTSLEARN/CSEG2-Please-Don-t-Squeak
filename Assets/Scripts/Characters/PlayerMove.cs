using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 2f; // Speed of the player movement

    private Rigidbody2D rb; // Reference to the Rigidbody2D component
    private Vector2 movement; // Store the player's movement input

    

    void Awake() // Awake is called when the script instance is being loaded
    {
        rb = GetComponent<Rigidbody2D>();
    }

    

    void Update() // Update is called once per frame
    {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); // Get the player's input for movement
        movement = movement.normalized; // Normalize the movement vector to prevent faster diagonal movement
    }

    

    void FixedUpdate() // FixedUpdate is called every fixed framerate frame
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime); // Move the player based on the input and speed
    }
}
