using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;      // Movement speed multiplier
    public float maxSpeed = 5f;   // Maximum movement speed
    public float drag = 0.95f;    // Damping factor to slow down the player

    private Rigidbody rb;

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();

        // Ensure the Rigidbody is set up for physics-based movement
        rb.drag = 0; // We manage drag manually for better control
        rb.angularDrag = 0;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY |  RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        // Get input for movement
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Calculate movement force
        Vector3 force = new Vector3(moveX, 0, moveZ) * speed;

        // Apply force to the Rigidbody
        rb.AddForce(force, ForceMode.Force);

        // Clamp the velocity to the maximum speed
        rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);

        // Apply manual drag for smoother stopping
        rb.velocity *= drag;
    }
}
