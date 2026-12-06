using UnityEngine;
using UnityEngine.InputSystem;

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
        var kb = Keyboard.current;
        if (kb == null) return;

        float moveX = 0f;
        float moveY = 0f;

        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveY -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveY += 1f;

        Vector2 direction = new Vector2(moveX, moveY).normalized;
        rb.linearVelocity = direction * speed;
    }
}
