using UnityEngine;
using UnityEngine.Pool;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance { get; private set; }

    [SerializeField] private Bullet bulletPrefab;
    private ObjectPool<Bullet> pool;

    void Awake()
    {
        Instance = this;
        pool = new ObjectPool<Bullet>(
            createFunc: () => Instantiate(bulletPrefab),
            actionOnGet: b => b.gameObject.SetActive(true),
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => { if (b != null) Destroy(b.gameObject); },
            defaultCapacity: 100,
            maxSize: 1000);
    }

    public Bullet Get(Vector2 pos, Vector2 dir, int damage)
    {
        Bullet b = pool.Get();
        b.transform.position = pos;
        b.Init(dir, this, damage);
        return b;
    }

    public void Release(Bullet b) { pool.Release(b); }
}