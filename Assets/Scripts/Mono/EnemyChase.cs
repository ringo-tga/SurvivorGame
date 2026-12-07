using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float rotateSpeed = 300f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        EnemyManager.Instance.Register(transform);
    }

    void OnDestroy()
    {
        if (EnemyManager.Instance != null)
            EnemyManager.Instance.Unregister(transform);
    }

    public void SetSpeedMultiplier(float m) { speed *= m; }

    void Update()
    {
        Vector2 pos = transform.position;
        Vector2 dir = (Vector2)player.position - pos;

        transform.position = Vector2.MoveTowards(pos, player.position, speed * Time.deltaTime);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        float z = Mathf.MoveTowardsAngle(transform.eulerAngles.z, angle, rotateSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, 0, z);
    }
}