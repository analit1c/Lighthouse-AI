using UnityEngine;

public enum LighthouseUpgradeType
{
    Range,
    Intensity
}

[RequireComponent(typeof(Light))]
public class LighthouseUpgradeController : MonoBehaviour
{
    private Light beacon;

    private float baseRange;
    private float baseIntensity;

    public int RangeLevel { get; private set; }
    public int IntensityLevel { get; private set; }

    private void Awake()
    {
        beacon = GetComponent<Light>();

        baseRange = beacon.range;
        baseIntensity = beacon.intensity;

        RangeLevel = PlayerPrefs.GetInt("LK_Beacon_Range", 0);
        IntensityLevel = PlayerPrefs.GetInt("LK_Beacon_Intensity", 0);

        ApplyUpgrades();
    }

    public int GetLevel(LighthouseUpgradeType type)
    {
        return type == LighthouseUpgradeType.Range
            ? RangeLevel
            : IntensityLevel;
    }

    public int GetCoinCost(LighthouseUpgradeType type)
    {
        return 10 + GetLevel(type) * 10;
    }

    public int GetWoodCost(LighthouseUpgradeType type)
    {
        return 2 + GetLevel(type) * 2;
    }

    public bool TryUpgrade(
        LighthouseUpgradeType type,
        GameInventory inventory,
        out string message)
    {
        int level = GetLevel(type);

        if (level >= 5)
        {
            message = "Maximum level reached.";
            return false;
        }

        int coins = GetCoinCost(type);
        int wood = GetWoodCost(type);

        if (inventory.Coins < coins || inventory.Wood < wood)
        {
            message = "Not enough coins or wood.";
            return false;
        }

        if (!inventory.SpendCoins(coins))
        {
            message = "Not enough coins.";
            return false;
        }

        if (!inventory.SpendResource("wood", wood))
        {
            inventory.AddCoins(coins);
            message = "Not enough wood.";
            return false;
        }

        if (type == LighthouseUpgradeType.Range)
        {
            RangeLevel++;
            PlayerPrefs.SetInt("LK_Beacon_Range", RangeLevel);
        }
        else
        {
            IntensityLevel++;
            PlayerPrefs.SetInt("LK_Beacon_Intensity", IntensityLevel);
        }

        PlayerPrefs.Save();
        ApplyUpgrades();

        message = "Lighthouse upgraded!";
        if (RangeLevel >= 5 && IntensityLevel >= 5)
            LighthouseEndScreen.Show();
        return true;
    }

    private void ApplyUpgrades()
    {
        if (beacon == null) return;

        beacon.range = baseRange * (1f + RangeLevel * 0.25f);
        beacon.intensity = baseIntensity * (1f + IntensityLevel * 0.20f);
    }
}
