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

        GameObject target = FindNearestEnemy();
        if (target == null) return;

        timer = 0f;
        Vector2 dir = target.transform.position - transform.position;
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Init(dir);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDist = range;

        foreach (GameObject e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = e;
            }
        }
        return nearest;
    }
}