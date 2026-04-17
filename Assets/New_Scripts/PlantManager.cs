using UnityEngine;
using System.Collections; // NEW: Required for Coroutines

public class PlantManager : MonoBehaviour
{
    [Header("Spawning Setup")]
    public GameObject cubePrefab;
    public GameObject cylinderPrefab;
    public Transform spawnPoint;

    [Header("Pusher Setup")]
    public Transform pusherArm; 
    public float pushDistance = 1.5f;
    public float pushSpeed = 5f;
    public Vector3 pushDirection = Vector3.forward; 
    
    // NEW: The delay timer (in seconds) you can change in the Inspector
    public float pusherDelay = 0.5f; 
    
    private Vector3 pusherOriginalPos;
    private bool isPushing = false;

    void Start()
    {
        if (pusherArm != null) pusherOriginalPos = pusherArm.position;
    }

    void Update()
    {
        if (pusherArm != null)
        {
            Vector3 worldPushDirection = pusherArm.TransformDirection(pushDirection.normalized);
            Vector3 targetPos = isPushing ? pusherOriginalPos + worldPushDirection * pushDistance : pusherOriginalPos;
            
            pusherArm.position = Vector3.Lerp(pusherArm.position, targetPos, Time.deltaTime * pushSpeed);

            if (isPushing && Vector3.Distance(pusherArm.position, targetPos) < 0.1f)
            {
                isPushing = false;
            }
        }
    }

    public void StartPlant()
    {
        Conveyor.isRunning = true;
        Debug.Log("Start button was pressed! Plant is running.");
        SpawnWorkpiece(); 
    }

    public void StopPlant()
    {
        Conveyor.isRunning = false;
        Debug.Log("Stop button was pressed! Plant stopped and clearing scene.");

        // 1. Find and destroy all Cubes
        GameObject[] cubes = GameObject.FindGameObjectsWithTag("Cube");
        foreach (GameObject cube in cubes)
        {
            Destroy(cube);
        }

        // 2. Find and destroy all Cylinders
        GameObject[] cylinders = GameObject.FindGameObjectsWithTag("Cylinder");
        foreach (GameObject cylinder in cylinders)
        {
            Destroy(cylinder);
        }
    }

    public void SpawnWorkpiece()
    {
        if (!Conveyor.isRunning) return;

        GameObject prefabToSpawn = Random.value > 0.5f ? cubePrefab : cylinderPrefab;
        Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
    }

    // UPDATED: Now it triggers the Coroutine instead of pushing instantly
    public void ActivatePusher()
    {
        // We also check !isPushing so we don't accidentally trigger the delay multiple times 
        // if the object stays inside the sensor for a few frames
        if (Conveyor.isRunning && !isPushing)
        {
            StartCoroutine(PushAfterDelay());
        }
    }

    // NEW: The Coroutine that handles the waiting
    private IEnumerator PushAfterDelay()
    {
        // 1. Wait for the amount of time specified in the Inspector
        yield return new WaitForSeconds(pusherDelay);
        
        // 2. Then fire the pusher
        isPushing = true;
    }
}