using UnityEngine;

public class BottomSensor : MonoBehaviour
{
    public bool detected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") || other.CompareTag("Cylinder"))
        {
            detected = true;
            Debug.Log("Bottom Sensor Triggered");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        detected = false;
    }
}