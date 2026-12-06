using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHp = 99999999; //100
    [SerializeField] private GameOverUI gameOverUI;
    [SerializeField] private Slider hpBar;

    private int hp;

    void Start()
    {
        hp = maxHp;
        hpBar.value = 1f;
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        hpBar.value = (float)hp / maxHp;

        if (hp <= 0)
        {
            Debug.Log("Game Over");
            gameOverUI.Show();
        }
    }
}