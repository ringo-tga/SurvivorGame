using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position, player.position, speed * Time.deltaTime);
    }
}