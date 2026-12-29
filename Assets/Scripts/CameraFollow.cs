using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float MoveSpeed = 5f;
    private float zOffset;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        zOffset = transform.position.z;
    }

    // LateUpdate is called once per frame after all Update calls have been made
    void LateUpdate()
    {
        Vector3 targetsXYZ = new Vector3(target.position.x, target.position.y, zOffset);
        transform.position = Vector3.Lerp(transform.position, targetsXYZ, MoveSpeed * Time.deltaTime);
    }
}