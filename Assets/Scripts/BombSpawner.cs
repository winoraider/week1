using UnityEngine;

public class BombSpawner : MonoBehaviour
{
    public GameObject bombPrefab;
    public float spawnInterval = 1.5f;
    public float spawnRange = 8f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnBomb), 1f, spawnInterval);
    }

    void SpawnBomb()
    {
        Vector3 pos = new Vector3(
            Random.Range(-spawnRange, spawnRange),
            10f, // çÇÇ≥
            Random.Range(-spawnRange, spawnRange)
        );
        Instantiate(bombPrefab, pos, Quaternion.identity);
    }
}
