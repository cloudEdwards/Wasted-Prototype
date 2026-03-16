using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKFootSolver : MonoBehaviour
{
    [SerializeField] LayerMask terrainLayer = default;
    [SerializeField] Transform body = default;
    [SerializeField] IKFootSolver otherFoot = default;
    [SerializeField] float speed = 1;
    [SerializeField] float stepDistance = 4;
    [SerializeField] float stepLength = 4;
    [SerializeField] float stepHeight = 1;
    [SerializeField] Vector3 footOffset = default;
    [SerializeField] float footSpacing;
    Vector3 oldPosition, currentPosition, newPosition;
    Vector3 oldNormal, currentNormal, newNormal;
    float lerp;

    private void Start()
    {
        // footSpacing = transform.localPosition.x;
    
        currentPosition = newPosition = oldPosition = transform.position;
        currentNormal = newNormal = oldNormal = transform.up;
        lerp = 1;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = currentPosition;
        transform.up = currentNormal;

        // Simplified test ray (pointing straight down from the foot)
        Vector3 rayOrigin = body.position + (body.right * footSpacing);
        Vector3 rayDirection = Vector3.down;

        Debug.DrawLine(rayOrigin, rayOrigin + rayDirection * 50, Color.red, 10f);
        
        var raycast = Physics.Raycast(rayOrigin, rayDirection, out RaycastHit info, 50, terrainLayer.value);

        if (raycast)
        {
            // Debug.Log("Ray hit: " + info.collider.gameObject.name);
            // Debug.Log("Hit position: " + info.point);
            // Debug.Log("Hit normal: " + info.normal);
            
            // Ensure step logic works properly when raycast hits
            if (Vector3.Distance(newPosition, info.point) > stepDistance && !otherFoot.IsMoving() && lerp >= 1)
            {
                lerp = 0;
                int direction = body.InverseTransformPoint(info.point).z > body.InverseTransformPoint(newPosition).z ? 1 : -1;
                newPosition = info.point + (body.forward * stepLength * direction) + footOffset;
                newNormal = info.normal;
            }
        }

        // Foot movement and interpolation
        if (lerp < 1)
        {
            Vector3 tempPosition = Vector3.Lerp(oldPosition, newPosition, lerp);
            tempPosition.y += Mathf.Sin(lerp * Mathf.PI) * stepHeight;

            currentPosition = tempPosition;
            currentNormal = Vector3.Lerp(oldNormal, newNormal, lerp);
            lerp += Time.deltaTime * speed;
        }
        else
        {
            oldPosition = newPosition;
            oldNormal = newNormal;
        }
    }

    private void OnDrawGizmos()
    {
        // Draw the gizmo to visualize the foot position
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(newPosition, 0.5f);

        // Visualize the raycast in the scene view
        if (body != null)
        {
            Vector3 rayOrigin = body.position + (body.right * footSpacing);
            Vector3 rayDirection = Vector3.down;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(rayOrigin, rayOrigin + rayDirection * 50);
        }
    }

    public bool IsMoving()
    {
        return lerp < 1;
    }
}
