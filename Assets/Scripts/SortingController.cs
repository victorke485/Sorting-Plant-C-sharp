using UnityEngine;
using System.Collections;

public class SortingController : MonoBehaviour
{
    public TopSensor topSensor;
    public BottomSensor bottomSensor;
    public GameObject cylinderPusher;

    public float pushDistance = 0.2f;
    public float pushSpeed = 0.5f;
    public float pushDelay = 0.5f;

    private Vector3 startPos;
    private bool isPushing = false;

    void Start()
    {
        startPos = cylinderPusher.transform.position;
    }

    void Update()
    {
        if (bottomSensor.detected && topSensor.detected && !isPushing)
        {
            Debug.Log("Cube detected → Push to first box");
            StartCoroutine(PushRoutine());
        }
    }

    IEnumerator PushRoutine()
    {
        isPushing = true;

        yield return new WaitForSeconds(pushDelay);

        Vector3 pushDir = cylinderPusher.transform.forward.normalized;
        Vector3 target = startPos + pushDir * pushDistance;

        // extend
        while (Vector3.Distance(cylinderPusher.transform.position, target) > 0.01f)
        {
            cylinderPusher.transform.position = Vector3.MoveTowards(
                cylinderPusher.transform.position,
                target,
                pushSpeed * Time.deltaTime
            );

            yield return null;
        }

        yield return new WaitForSeconds(0.2f);

        // retract
        while (Vector3.Distance(cylinderPusher.transform.position, startPos) > 0.01f)
        {
            cylinderPusher.transform.position = Vector3.MoveTowards(
                cylinderPusher.transform.position,
                startPos,
                pushSpeed * Time.deltaTime
            );

            yield return null;
        }

        isPushing = false;
    }
}