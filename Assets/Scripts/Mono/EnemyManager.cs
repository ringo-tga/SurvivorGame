using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [SerializeField] private Transform player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float hitRadius = 0.5f;
    [SerializeField] private float hitCooldown = 0.5f;
    [SerializeField] private int damagePerEnemy = 1;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float minDist = 0.6f;
    [SerializeField] private float pushStrength = 4f;

    private readonly Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
    private readonly List<List<int>> pool = new List<List<int>>();
    private Vector2[] push = new Vector2[0];

    public Vector2 GetPush(int index) => index < push.Length ? push[index] : Vector2.zero;

    private readonly List<Transform> enemies = new List<Transform>();
    private float lastHitTime;

    public IReadOnlyList<Transform> Enemies => enemies;

    void Awake()
    {
        Instance = this;
    }

    public void Register(Transform e) { enemies.Add(e); }

    public void Unregister(Transform e) { enemies.Remove(e); }

    public Transform FindNearest(Vector2 from, float range)
    {
        Transform nearest = null;
        float minSqr = range * range;

        for (int i = 0; i < enemies.Count; i++)
        {
            float sqr = ((Vector2)enemies[i].position - from).sqrMagnitude;
            if (sqr < minSqr)
            {
                minSqr = sqr;
                nearest = enemies[i];
            }
        }
        return nearest;
    }

    public Transform FindHit(Vector2 from, float radius)
    {
        float sqrRadius = radius * radius;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (((Vector2)enemies[i].position - from).sqrMagnitude <= sqrRadius)
                return enemies[i];
        }
        return null;
    }

    void Update()
    {
        if (Time.time < lastHitTime + hitCooldown) return;

        float sqrRadius = hitRadius * hitRadius;
        Vector2 p = player.position;
        int touching = 0;

        for (int i = 0; i < enemies.Count; i++)
        {
            Vector2 d = (Vector2)enemies[i].position - p;
            if (d.sqrMagnitude <= sqrRadius) touching++;
        }

        if (touching > 0)
        {
            lastHitTime = Time.time;
            playerHealth.TakeDamage(touching * damagePerEnemy);
        }
    }

    void LateUpdate()
    {
        int n = enemies.Count;
        if (push.Length < n) push = new Vector2[n * 2];

        // 셀 리스트 재사용(할당 방지)
        foreach (var kv in grid) { kv.Value.Clear(); pool.Add(kv.Value); }
        grid.Clear();

        for (int i = 0; i < n; i++)
        {
            push[i] = Vector2.zero;
            Vector2 p = enemies[i].position;
            var cell = new Vector2Int(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.y / cellSize));
            if (!grid.TryGetValue(cell, out var list))
            {
                list = pool.Count > 0 ? pool[pool.Count - 1] : new List<int>();
                if (pool.Count > 0) pool.RemoveAt(pool.Count - 1);
                grid[cell] = list;
            }
            list.Add(i);
        }

        float minSqr = minDist * minDist;
        for (int i = 0; i < n; i++)
        {
            Vector2 p = enemies[i].position;
            var c = new Vector2Int(Mathf.FloorToInt(p.x / cellSize), Mathf.FloorToInt(p.y / cellSize));
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (!grid.TryGetValue(new Vector2Int(c.x + dx, c.y + dy), out var l)) continue;
                    for (int k = 0; k < l.Count; k++)
                    {
                        int j = l[k];
                        if (j == i) continue;
                        Vector2 d = p - (Vector2)enemies[j].position;
                        float sq = d.sqrMagnitude;
                        if (sq >= minSqr) continue;
                        if (sq < 0.0001f) d = Random.insideUnitCircle * 0.01f; // 완전 겹침 보호
                        else d /= Mathf.Sqrt(sq);
                        push[i] += d * (1f - Mathf.Sqrt(Mathf.Max(sq, 0.0001f)) / minDist);
                    }
                }
        }

        for (int i = 0; i < n; i++)
            enemies[i].position += (Vector3)(push[i] * pushStrength * Time.deltaTime);
    }
}