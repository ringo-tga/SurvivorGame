using UnityEngine;

public class PlayerExp : MonoBehaviour
{
    [SerializeField] private LevelUpUI levelUpUI;
    private int level = 1;
    private int exp = 0;
    private int expToNext = 5;

    public void AddExp(int amount)
    {
        exp += amount;

        if (exp >= expToNext)
        {
            exp -= expToNext;
            level++;
            expToNext += 3;
            Debug.Log("Level Up! Lv." + level);
            levelUpUI.Show();
        }
    }
}