using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerFlashlight : MonoBehaviour
{
    [SerializeField] private Light2D flashlight;
    [SerializeField] private Light2D PlayerSpotLight;
    [SerializeField] private bool followMouse = false; // Check in Inspector for mouse aim, uncheck for 8-way WASD

    private Vector2 movement;
    private bool isOn = true;

    void Update()
    {
        // Press F to turn the flashlight on or off
        if (Input.GetKeyDown(KeyCode.F))
        {
            isOn = !isOn;
            flashlight.enabled = isOn;
            PlayerSpotLight.enabled = isOn;
        }

        if (followMouse)
        {
            // Convert mouse screen position into 2D world position
            
        }
        else
        {
            // 8-direction movement aim (up, down, left, right, and all 4 diagonals)
            movement.x = Input.GetAxisRaw("Horizontal");
            movement.y = Input.GetAxisRaw("Vertical");

            if (movement != new Vector2(0, 0))
            {
                flashlight.transform.up = movement;
            }
        }
    }
}
