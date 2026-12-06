using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float hitRadius = 0.4f;
    private Vector2 direction;

    public void Init(Vector2 dir)
    {
        direction = dir.normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        Transform target = EnemyManager.Instance.FindHit(transform.position, hitRadius);
        if (target != null)
        {
            target.GetComponent<EnemyHealth>().TakeDamage(1);
            Destroy(gameObject);
        }
    }
}