using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public float spawnInterval = 3f;
    public float minSpawnInterval = 0.5f;
    public float spawnIntervalDecreaseFactor = 0.95f;
    public GameObject zombiePrefab;
    public Transform playerTransform;

    private float timeSinceLastSpawn = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnZombie();
            timeSinceLastSpawn = 0f;
        }

        timeSinceLastSpawn += Time.deltaTime;
    }

    void SpawnZombie()
    {
        Instantiate(zombiePrefab, playerTransform.position + ChooseRandomSpot(), Quaternion.identity);
        spawnInterval = Mathf.Max(minSpawnInterval, spawnInterval * spawnIntervalDecreaseFactor);
    }

    private Vector3 ChooseRandomSpot(float outerRadius = 5f, float innerRadius = 1.5f)
    {
        float spawnableRadius = outerRadius - innerRadius;
        float x = Random.Range(-spawnableRadius, spawnableRadius);
        float y = Random.Range(-spawnableRadius, spawnableRadius);

        x += x > 0 ? innerRadius : -innerRadius;
        y += y > 0 ? innerRadius : -innerRadius;

        return new Vector3(x, y, 0f);
    }
}
