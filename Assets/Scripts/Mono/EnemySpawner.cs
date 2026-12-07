using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private WaveData waveData;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private int maxAlive = 2000;

    private float elapsed;
    private float timer;

    void Update()
    {
        elapsed += Time.deltaTime;
        timer += Time.deltaTime;

        WaveEntry wave = GetCurrentWave();
        if (wave == null) return;
        if (timer < wave.spawnInterval) return;
        timer = 0f;

        int room = maxAlive - EnemyManager.Instance.Enemies.Count;
        int count = Mathf.Min(wave.countPerSpawn, room);

        for (int i = 0; i < count; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * spawnRadius;
            Vector2 pos = (Vector2)player.position + offset;
            GameObject e = Instantiate(enemyPrefab, pos, Quaternion.identity);
            e.GetComponent<EnemyHealth>().SetHp(wave.enemyHp);
            e.GetComponent<EnemyChase>().SetSpeedMultiplier(wave.speedMultiplier);
        }
    }

    WaveEntry GetCurrentWave()
    {
        foreach (WaveEntry w in waveData.waves)
        {
            if (elapsed >= w.startTime && elapsed < w.startTime + w.duration)
                return w;
        }
        return null;
    }
}