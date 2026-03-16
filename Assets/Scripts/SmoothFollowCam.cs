using UnityEngine;

public class SmoothFollowCam : MonoBehaviour
{
    public Transform target;        // The target to follow (e.g., player or vehicle)
    public Vector3 offset = new Vector3(0, 10, -10); // Camera offset from the target
    public float followSpeed = 5f;  // Speed at which the camera follows the target
    public float rotationSpeed = 2f; // Speed at which the camera rotates to face the target

    void LateUpdate()
    {
        if (target == null) return;

        // Smoothly move the camera to the target position with the offset
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // Smoothly rotate the camera to face the target
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSpeed * Time.deltaTime);
    }
}
