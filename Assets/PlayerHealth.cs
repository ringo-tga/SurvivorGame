using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 100;
    [SerializeField] private GameOverUI gameOverUI;
    private int hp;

    void Start()
    {
        hp = maxHp;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            hp -= 1;
            Debug.Log("HP: " + hp);

            if (hp <= 0)
            {
                Debug.Log("Game Over");
                gameOverUI.Show();
            }
        }
    }
}