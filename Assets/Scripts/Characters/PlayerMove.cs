using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Sprite[] walkFrames;
    [SerializeField] private int idleFrameIndex = 1;
    [SerializeField] private float walkFps = 8f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private int currentFrameIndex;
    private float frameTimer;
    private bool wasMoving;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentFrameIndex = GetClampedIdleIndex();
    }

    void Update()
    {
        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        movement = movement.normalized;
        UpdateWalkAnimation();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    private void UpdateWalkAnimation()
    {
        if (spriteRenderer == null) return;

        if (movement.x < 0f) spriteRenderer.flipX = true;
        else if (movement.x > 0f) spriteRenderer.flipX = false;

        if (walkFrames == null || walkFrames.Length == 0) return;

        bool isMoving = movement.sqrMagnitude > 0f;
        if (!isMoving)
        {
            currentFrameIndex = GetClampedIdleIndex();
            frameTimer = 0f;
            spriteRenderer.sprite = walkFrames[currentFrameIndex];
            wasMoving = false;
            return;
        }

        if (!wasMoving)
        {
            currentFrameIndex = 0;
            frameTimer = 0f;
            wasMoving = true;
        }
        else
        {
            frameTimer += Time.deltaTime;
            float frameDuration = 1f / Mathf.Max(1f, walkFps);
            while (frameTimer >= frameDuration)
            {
                frameTimer -= frameDuration;
                currentFrameIndex = (currentFrameIndex + 1) % walkFrames.Length;
            }
        }

        spriteRenderer.sprite = walkFrames[currentFrameIndex];
    }

    private int GetClampedIdleIndex()
    {
        if (walkFrames == null || walkFrames.Length == 0) return 0;
        return Mathf.Clamp(idleFrameIndex, 0, walkFrames.Length - 1);
    }
}
