using UnityEngine;

public enum UpgradeType { FireRate, Damage, ProjectileCount }

[CreateAssetMenu(menuName = "Game/Upgrade")]
public class UpgradeData : ScriptableObject
{
    public string title;
    public UpgradeType type;
    public float value;
}