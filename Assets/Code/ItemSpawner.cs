using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [SerializeField] PickupItem itemPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] float spawnInterval = 10f;

    float spawnTimer;


    void Start()
    {
        SpawnItem();
    }

    void Update()
    {
        spawnInterval -= 0.03f * Time.deltaTime;
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnItem();
            spawnTimer = 0f;
        }
    }

    void SpawnItem()
    {
        Instantiate(itemPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}
