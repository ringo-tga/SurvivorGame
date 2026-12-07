using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float rotateSpeed = 300f;
    [SerializeField] private float stopDistance = .02f;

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
        Vector2 playerPos = player.position;

        // 플레이어 방향과 거리 계산
        Vector2 dir = playerPos - pos;
        float distance = dir.magnitude;

        // 일정 거리보다 멀면 플레이어 방향으로 이동
        if (distance > stopDistance)
        {
            transform.position = Vector2.MoveTowards(
                pos,
                playerPos,
                speed * Time.deltaTime
            );
        }

        // 플레이어 방향을 바라보도록 회전
        float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        float z = Mathf.MoveTowardsAngle(
            transform.eulerAngles.z,
            ang,
            rotateSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(0, 0, z);
    }
}