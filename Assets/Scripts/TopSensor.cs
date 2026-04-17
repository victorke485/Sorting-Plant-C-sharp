using UnityEngine;

public class TopSensor : MonoBehaviour
{
    public bool detected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube"))
        {
            detected = true;
            Debug.Log("Cube Detected by Top Sensor");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        detected = false;
    }
}