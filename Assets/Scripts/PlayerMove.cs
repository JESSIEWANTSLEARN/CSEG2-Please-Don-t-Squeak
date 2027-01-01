using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 movement; 
    private PlayerStat player;

    [SerializeField] private float WalkSpeed = 4f;
    [SerializeField] private float SprintSpeed = 8f;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        player = GetComponent<PlayerStat>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        float CurrentSpeed = WalkSpeed;

        if (Input.GetKey(KeyCode.LeftShift) && player.GetStamina() >= 1)
        {
            CurrentSpeed = SprintSpeed;
            player.StaminaDrain();
        }

        movement = movement.normalized * CurrentSpeed;
    }

    // FixedUpdate is called once per fixed frame rate
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);
    }
}