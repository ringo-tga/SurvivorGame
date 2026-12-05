using UnityEngine;
using TMPro;

public class LevelUpUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerMove playerMove;
    [SerializeField] private TMP_Text[] optionTexts;

    public void Show()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;
        optionTexts[0].text = "Attack Speed +20%";
        optionTexts[1].text = "Move Speed +20%";
        optionTexts[2].text = "Range +2";
    }

    public void Select(int index)
    {
        if (index == 0) playerAttack.UpgradeFireRate();
        else if (index == 1) playerMove.UpgradeSpeed();
        else playerAttack.UpgradeRange();

        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}