using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public float speed = 2f;
    public Vector3 direction = Vector3.forward;
    
    // We keep the isRunning variable so the Start/Stop buttons still work
    public static bool isRunning = false; 

    private void OnCollisionStay(Collision collision)
    {
        // Only move the object if the plant is running and it's a valid workpiece
        if (isRunning && (collision.gameObject.CompareTag("Cube") || collision.gameObject.CompareTag("Cylinder")))
        {
            // Using collision.rigidbody is a cleaner way to get the component!
            Rigidbody rb = collision.rigidbody; 

            if (rb != null)
            {
                // Note: If your conveyors are rotated, you might need to change 'direction' 
                // to 'transform.forward' so they move along the belt's local rotation.
                rb.linearVelocity = direction * speed;
            }
        }
    }
}