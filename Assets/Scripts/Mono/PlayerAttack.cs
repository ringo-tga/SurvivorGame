using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float fireInterval = 0.5f;
    [SerializeField] private float range = 8f;
    private float timer;
    private int damage = 1;
    private int projectileCount = 1;
    [SerializeField] private float spreadAngle = 10f;

    public void MultiplyFireInterval(float m) { fireInterval = Mathf.Max(0.05f, fireInterval * m); }
    public void AddDamage(int v) { damage += v; }
    public void AddProjectiles(int v) { projectileCount += v; }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < fireInterval) return;

        Transform target = EnemyManager.Instance.FindNearest(transform.position, range);
        if (target == null) return;

        timer = 0f;
        Vector2 baseDir = target.position - transform.position;
        float start = -spreadAngle * (projectileCount - 1) * 0.5f;

        for (int i = 0; i < projectileCount; i++)
        {
            Vector2 dir = Quaternion.Euler(0, 0, start + spreadAngle * i) * baseDir;
            BulletPool.Instance.Get(transform.position, dir, damage);
        }
    }
}