using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float FollowSpeed = 1f; // Speed of the player movement
    public Transform target; // Reference to the target (player) transform



    void LateUpdate() // LateUpdate is called once per frame after all Update calls
    {
        if (target == null) return; // If the target is not assigned, exit the method to avoid errors
        Vector3 CamPosition = new Vector3(target.position.x, target.position.y, -10f); // Set the camera's position to follow the target while maintaining a fixed z-axis value
        transform.position = Vector3.Lerp(transform.position, CamPosition, FollowSpeed * Time.fixedDeltaTime); // Smoothly interpolate the camera's position towards the target's position using linear interpolation (Lerp)

    }
}
