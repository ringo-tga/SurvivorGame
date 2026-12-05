using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int hp = 1;
    [SerializeField] private GameObject gemPrefab;

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            Instantiate(gemPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}