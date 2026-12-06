using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private int maxEnemies = 1000;
    [SerializeField] private int batchSize = 50;
    private int spawned;
    private float timer;

    void Update()
    {
        if (spawned >= maxEnemies) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0f;

        int count = Mathf.Min(batchSize, maxEnemies - spawned);
        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * spawnRadius;
            Vector2 spawnPos = (Vector2)player.position + offset;
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
        spawned += count;
    }
}