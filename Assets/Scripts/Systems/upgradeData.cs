using UnityEngine;

public enum UpgradeRarity
{
    Common,
    Rare,
    Legendary
}

public enum UpgradeCategory
{
    PermanentStat,
    TemporaryStat,
    Instant,
    LegendaryAbility
}

public enum UpgradeEffect
{
    Damage,
    MovementSpeed,
    GrappleRange,
    GrappleCooldown,
    FireCooldown,
    Heal,
    MaxHealth,
    GroundPoundDamage,

    PhaseDash,

    Fireball,
    DeathExplosion,
    ElectricAura,
    ExtraDash,
    WebSnare,
    Vampirism
}

[CreateAssetMenu(
    fileName = "NewUpgrade",
    menuName = "SpiderHog/Upgrade"
)]
public class UpgradeData : ScriptableObject
{
    [Header("Basic Information")]
    public string upgradeID;
    public string upgradeName;
    [TextArea(2, 4)]
    public string description;

    [Header("Appearance")]
    public UpgradeRarity rarity;
    public Sprite icon;

    [Header("Purchase")]
    public int price = 50;
    public UpgradeCategory category;

    [Header("Upgrade Effect")]
    public UpgradeEffect effect;

    [Tooltip("Primary effect amount or increase per purchase.")]
    public float effectValue = 0.1f;

    [Tooltip("Additional effect value, used by certain abilities.")]
    public float secondaryValue = 0f;

    [Tooltip("Duration in seconds. Only used by temporary upgrades.")]
    public float duration = 0f;

    [Tooltip("Cooldown in seconds for active abilities.")]
    public float cooldown = 0f;

    [Header("Stacking")]
    [Tooltip("Maximum purchases. Use 0 for unlimited.")]
    public int maxStacks = 0;
}