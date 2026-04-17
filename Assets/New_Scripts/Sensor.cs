using UnityEngine;

public class Sensor : MonoBehaviour
{
    public enum SensorType { Sensor2_Spawner, Sensor3_Sorter }
    public SensorType type;
    
    private PlantManager plantManager;

    void Start()
    {
        // Automatically find the manager in the scene
        plantManager = FindObjectOfType<PlantManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!Conveyor.isRunning) return;

        if (type == SensorType.Sensor2_Spawner)
        {
            // When any workpiece passes Sensor 2, spawn a new one
            if (other.CompareTag("Cube") || other.CompareTag("Cylinder"))
            {
                plantManager.SpawnWorkpiece();
            }
        }
        else if (type == SensorType.Sensor3_Sorter)
        {
            // When a CUBE passes Sensor 3, activate the pusher
            if (other.CompareTag("Cube"))
            {
                plantManager.ActivatePusher();
            }
        }
    }
}