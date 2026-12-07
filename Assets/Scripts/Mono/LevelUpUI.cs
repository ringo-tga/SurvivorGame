using UnityEngine;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private TMP_Text[] optionTexts;
    [SerializeField] private UpgradeData[] upgrades;

    public void Show()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;

        for (int i = 0; i < optionTexts.Length && i < upgrades.Length; i++)
            optionTexts[i].text = upgrades[i].title;
    }

    public void Select(int index)
    {
        Apply(upgrades[index]);
        panel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Apply(UpgradeData u)
    {
        //Debug.Log($"Apply: {u.title}, type={u.type}, value={u.value}");
        switch (u.type)
        {
            case UpgradeType.FireRate: playerAttack.MultiplyFireInterval(u.value); break;
            case UpgradeType.Damage: playerAttack.AddDamage((int)u.value); break;
            case UpgradeType.ProjectileCount: playerAttack.AddProjectiles((int)u.value); break;
        }
    }
}