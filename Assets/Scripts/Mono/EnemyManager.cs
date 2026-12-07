using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [SerializeField] private Transform player;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float hitRadius = 0.5f;
    [SerializeField] private float hitCooldown = 0.5f;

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

        for (int i = 0; i < enemies.Count; i++)
        {
            Vector2 d = (Vector2)enemies[i].position - p;
            if (d.sqrMagnitude <= sqrRadius)
            {
                lastHitTime = Time.time;
                playerHealth.TakeDamage(1);
                break;
            }
        }
    }
}