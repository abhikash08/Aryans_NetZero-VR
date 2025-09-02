using UnityEngine;

public class HemisphereSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject objectToSpawn;
    public float spawnInterval = 0.1f;
    public float hemisphereRadius = 10f;

    private float timer;
    private bool isSpawning = false;

    void Update()
    {
        if (!isSpawning || objectToSpawn == null) return;

        timer += Time.deltaTime;
        
        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0f;
        }
    }

    void SpawnObject()
    {
        Vector3 spawnPosition = GetRandomHemispherePosition();
        Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
    }

    Vector3 GetRandomHemispherePosition()
    {
        float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float randomDistance = Random.Range(0f, hemisphereRadius);
        
        float x = Mathf.Cos(randomAngle) * randomDistance;
        float z = Mathf.Sin(randomAngle) * randomDistance;
        float y = Mathf.Sqrt(hemisphereRadius * hemisphereRadius - randomDistance * randomDistance);
        
        return transform.position + new Vector3(x, Mathf.Abs(y), z);
    }

    public void StartSpawning()
    {
        isSpawning = true;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }
}