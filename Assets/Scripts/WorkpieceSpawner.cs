using UnityEngine;
using System.Collections;

public class WorkpieceSpawner : MonoBehaviour
{
    public GameObject cubePrefab;
    public GameObject cylinderPrefab;

    public float spawnInterval = 3f;

    private Coroutine spawnRoutine;

    public void StartSpawning()
    {
        if (spawnRoutine == null)
            spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(2f);

        while (true)
        {
            SpawnObject();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnObject()
    {
        int randomIndex = Random.Range(0, 2);
        GameObject prefab = randomIndex == 0 ? cubePrefab : cylinderPrefab;

        Instantiate(prefab, transform.position, prefab.transform.rotation);
    }
}