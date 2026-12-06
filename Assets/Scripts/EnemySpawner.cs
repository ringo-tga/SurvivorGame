using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private float spawnRadius = 12f;
    private float timer;

    [SerializeField] private int maxEnemies = 200;
    private int spawned;

    void Update()
    {
        if (spawned >= maxEnemies) return;

        timer += Time.deltaTime;
        if (timer < spawnInterval) return;
        timer = 0f;

        Vector2 offset = Random.insideUnitCircle.normalized * spawnRadius;
        Vector2 spawnPos = (Vector2)player.position + offset;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        spawned++;
    }
}