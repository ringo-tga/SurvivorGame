using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float hitRadius = 0.4f;
    private Vector2 direction;
    private float age;
    private int damage;
    private BulletPool pool;

    public void Init(Vector2 dir, BulletPool owner, int dmg)
    {
        pool = owner;
        damage = dmg;
        age = 0f;
        direction = dir.normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        age += Time.deltaTime;
        if (age >= lifeTime)
        {
            pool.Release(this);
            return;
        }

        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        Transform target = EnemyManager.Instance.FindHit(transform.position, hitRadius);
        if (target != null)
        {
            target.GetComponent<EnemyHealth>().TakeDamage(damage);
            pool.Release(this);
        }
    }
}