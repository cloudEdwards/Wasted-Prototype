using UnityEngine;

public class VehicleController : MonoBehaviour
{
    public float acceleration = 2000f;  // Forward/backward force
    public float maxSpeed = 15f;       // Maximum speed
    public float turnSpeed = 50f;      // Turning force multiplier
    public float drag = 0.98f;         // Drag factor for slowing down naturally
    public GameObject player;
    public Rigidbody playerRb;

    public float brakeTorque = 500f; // Amount of braking force applied
    public float decelerationRate = 10f; // Rate of deceleration when no input is detected


    public WheelCollider frontLeftWheel;
    public WheelCollider frontRightWheel;
    public WheelCollider rearLeftWheel;
    public WheelCollider rearRightWheel;

    private Rigidbody rb;
    private bool isDriving = false;


    public Transform frontLeftVisual;
    public Transform frontRightVisual;
    public Transform rearLeftVisual;
    public Transform rearRightVisual;

    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;


    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();

        // Ensure the Rigidbody is configured for physics-based movement
        rb.drag = 0; // We apply custom drag
        rb.angularDrag = 0;
        // rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    void Update()
    {
        // Check for exiting the vehicle
        if (isDriving)
        {
            // Directly set the position
            playerRb.position = rb.position;
        
            if (Input.GetKeyDown(KeyCode.Q)) {
                ExitVehicle();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDriving)
        {
            Drive();
        }
    }

    void UpdateWheelVisual(WheelCollider collider, Transform visualWheel)
    {
        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        visualWheel.position = position;
        visualWheel.rotation = rotation;
    }

    private void Drive()
    {
        float motor = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal") * maxSteeringAngle;


        if (motor != 0) {
            // Apply acceleration
            rearLeftWheel.motorTorque = motor * maxMotorTorque;
            rearRightWheel.motorTorque = motor * maxMotorTorque;
        } else {
            // Apply deceleration
            ApplyDeceleration(rearLeftWheel);
            ApplyDeceleration(rearRightWheel);
        }
        
        frontLeftWheel.steerAngle = steering;
        frontRightWheel.steerAngle = steering;

        UpdateWheelVisual(frontLeftWheel, frontLeftVisual);
        UpdateWheelVisual(frontRightWheel, frontRightVisual);
        UpdateWheelVisual(rearLeftWheel, rearLeftVisual);
        UpdateWheelVisual(rearRightWheel, rearRightVisual);
    }

    void ApplyDeceleration(WheelCollider wheel)
    {
        // Gradually reduce motor torque or apply brake torque
        if (wheel.motorTorque > 0)
        {
            wheel.motorTorque -= decelerationRate * Time.deltaTime;
        }
        else if (wheel.motorTorque < 0)
        {
            wheel.motorTorque += decelerationRate * Time.deltaTime;
        }

        // Optionally apply a small brake torque to prevent rolling
        // wheel.brakeTorque = brakeTorque;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Detect player entry trigger
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player near vehicle. Press 'E' to enter.");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            EnterVehicle(other.gameObject);
        }
    }

    private void EnterVehicle(GameObject player)
    {
        isDriving = true;
        player.transform.position = transform.position; // Enter position
        player.transform.parent = transform;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Collider>().enabled = false;
        playerRb.useGravity = false;
        playerRb.mass = 0;
        Debug.Log("Player entered the vehicle.");
    }

    private void ExitVehicle()
    {
        isDriving = false;
        Debug.Log("Player exited the vehicle.");
        // Re-enable the player and position them near the vehicle
        player.transform.parent = null;
        player.transform.position = transform.position + transform.right * 2f; // Exit position
        player.GetComponent<PlayerMovement>().enabled = true;
        player.GetComponent<Collider>().enabled = true;
        playerRb.useGravity = true;
        playerRb.mass = 1;
    }


    void OnDrawGizmos()
    {
        DrawWheelGizmos(frontLeftWheel);
        DrawWheelGizmos(frontRightWheel);
        DrawWheelGizmos(rearLeftWheel);
        DrawWheelGizmos(rearRightWheel);
    }

      void DrawWheelGizmos(WheelCollider collider)
    {
        if (collider == null) return;

        // Get collider properties
        Vector3 position = collider.transform.position;
        float radius = collider.radius;
        float suspensionDistance = collider.suspensionDistance;

        // Draw wheel
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(position, radius);

        // Draw suspension
        Gizmos.color = Color.red;
        Vector3 suspensionTop = position + (collider.transform.up * suspensionDistance);
        Gizmos.DrawLine(position, suspensionTop);
    }
}
