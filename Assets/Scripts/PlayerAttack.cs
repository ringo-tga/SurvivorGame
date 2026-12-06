using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireInterval = 0.5f;
    [SerializeField] private float range = 8f;
    private float timer;

    public void UpgradeFireRate() { fireInterval *= 0.8f; }
    public void UpgradeRange() { range += 2f; }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < fireInterval) return;

        Transform target = EnemyManager.Instance.FindNearest(transform.position, range);
        if (target == null) return;

        timer = 0f;
        Vector2 dir = target.position - transform.position;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Init(dir);
    }
}