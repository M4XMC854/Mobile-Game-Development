using TMPro;
using UnityEngine;

public class TierUpgradeManager : MonoBehaviour
{
    [SerializeField] CoinsManager CoinsManager;
    [SerializeField] RoundManager RoundManager;
    [SerializeField] RoundUpgradeManager RoundUpgradeManager;



    [Header("Quick Hands")]
    public int RollSpeedPercentage = 0;
    int RollSpeedIncrease = 5;
    public TextMeshProUGUI RollSpeedPercentageUI;
    public int RollSpeedCost = 20;
    float RollSpeedCostMultiplier = 1.45f;
    public TextMeshProUGUI RollSpeedCostUI;
    public int QuickHandsLevel = 1;


    [Header("Head Start")]
    public int StartingDots = 0;
    int StartingDotsIncrease = 50;
    public TextMeshProUGUI StartingDotsUI;
    public int StartingDotsCost = 15;
    float StartingDotsCostMultiplier = 1.40f;
    public TextMeshProUGUI StartingDotsCostUI;
    public int HeadStartLevel = 1;


    [Header("Deep Pockets")]
    public int AdditionalRollBudget = 0;
    int AdditionalRollBudgetIncrease = 2;
    public TextMeshProUGUI AdditionalRollBudgetUI;
    public int AdditionalRollBudgetCost = 25;
    float AdditionalRollBudgetCostMultiplier = 1.50f;
    public TextMeshProUGUI AdditionalRollBudgetCostUI;
    public int DeepPocketsLevel = 1;


    [Header("Lucky Charm")]
    public float AdditionalLuck = 0;
    float AdditionalLuckIncrease = 0.05f;
    public TextMeshProUGUI AdditionalLuckUI;
    public int AdditionalLuckCost = 25;
    float AdditionalLuckCostMultiplier = 1.50f;
    public TextMeshProUGUI AdditionalLuckCostUI;
    float SixChance;
    public int LuckyCharmLevel = 1;


    [Header("Coin Purse")]
    public int GoldIncreasePercentage = 0;
    int GoldIncrease = 5;
    public TextMeshProUGUI GoldIncreasePercentageUI;
    public int GoldIncreaseCost = 15;
    float GoldIncreaseCostMultiplier = 1.50f;
    public TextMeshProUGUI GoldIncreaseCostUI;
    public int CoinPurseLevel = 1;


    [Header("Auto Roller")]
    public bool AutoRollerActive = false;
    public float AutoRollerSpeed = 3.0f;
    float AutoRollerIncrease = 0.25f;
    public TextMeshProUGUI AutoRollerSpeedUI;
    public int AutoRollerCost = 45;
    float AutoRollerCostMultiplier = 1.50f;
    public TextMeshProUGUI AutoRollerCostUI;
    public int AutoRollerLevel = 1;
    public bool AutoRollerIsActive = false;


    [Header("Haggler")]
    public int RoundShopDiscount = 0;
    int RoundShopDiscountIncrease = 3;
    public TextMeshProUGUI RoundShopDiscountUI;
    public int RoundShopDiscountCost = 18;
    float RoundShopDiscountCostMultiplier = 1.45f;
    public TextMeshProUGUI RoundShopDiscountCostUI;
    public int HagglerLevel = 1;


    [Header("Final Stretch")]
    public float FinalStretchLuck = 0f;
    float FinalStretchIncrease = 0.15f;
    public TextMeshProUGUI FinalStretchLuckUI;
    public int FinalStretchCost = 20;
    float FinalStretchCostMultiplier = 1.35f;
    public TextMeshProUGUI FinalStretchCostUI;
    public int FinalStretchLevel = 1;


    [Header("Second Chance")]
    public int PercentageDotsCarriedOver = 25;
    int PercentageDotsCarriedOverIncrease = 5;
    public TextMeshProUGUI PercentageDotsCarriedOverUI;
    public int PercentageDotsCarriedOverCost = 15;
    float PercentageDotsCarriedOverCostMultiplier = 1.30f;
    public TextMeshProUGUI PercentageDotsCarriedOverCostUI;
    public int SecondChanceLevel = 1;



    private void Awake()
    {
        // Saving Upgrade for first time
        if (SaveManager.Data.Upgrades.Count == 0)
        {
            SaveManager.Change(data =>
            {
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Quick Hands", UpgradeLevel = QuickHandsLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Head Start", UpgradeLevel = HeadStartLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Deep Pockets", UpgradeLevel = DeepPocketsLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Lucky Charm", UpgradeLevel = LuckyCharmLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Coin Purse", UpgradeLevel = CoinPurseLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Auto Roller", UpgradeLevel = AutoRollerLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Haggler", UpgradeLevel = HagglerLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Final Stretch", UpgradeLevel = FinalStretchLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Second Chance", UpgradeLevel = SecondChanceLevel });
            });
        }

        // Loading the saved data for the upgrades
        foreach (var upgrade in SaveManager.Data.Upgrades)
        {
            switch (upgrade.UpgradeName)
            {
                case "Quick Hands":
                    QuickHandsLevel = upgrade.UpgradeLevel;

                    if (QuickHandsLevel > 1)
                    {
                        RollSpeedCost = 20;
                        for (int i = 1; i < QuickHandsLevel; i++)
                        {
                            RollSpeedCost = Mathf.RoundToInt(RollSpeedCost * RollSpeedCostMultiplier);
                        }

                        RollSpeedPercentage = 0 + (RollSpeedIncrease * (QuickHandsLevel - 1));
                    }

                    break;
                case "Head Start":
                    HeadStartLevel = upgrade.UpgradeLevel;

                    if (HeadStartLevel > 1)
                    {
                        StartingDotsCost = 15;
                        for (int i = 1; i < HeadStartLevel; i++)
                        {
                            StartingDotsCost = Mathf.RoundToInt(StartingDotsCost * StartingDotsCostMultiplier);
                        }

                        StartingDots = 0 + (StartingDotsIncrease * (HeadStartLevel - 1));
                    }

                    break;
                case "Deep Pockets":
                    DeepPocketsLevel = upgrade.UpgradeLevel;

                    if (DeepPocketsLevel > 1)
                    {
                        AdditionalRollBudgetCost = 25;
                        for (int i = 1; i < DeepPocketsLevel; i++)
                        {
                            AdditionalRollBudgetCost = Mathf.RoundToInt(AdditionalRollBudgetCost * AdditionalRollBudgetCostMultiplier);
                        }

                        AdditionalRollBudget = 0 + (AdditionalRollBudgetIncrease * (DeepPocketsLevel - 1));
                    }

                    break;
                case "Lucky Charm":
                    LuckyCharmLevel = upgrade.UpgradeLevel;

                    if (LuckyCharmLevel > 1)
                    {
                        AdditionalLuckCost = 25;
                        for (int i = 1; i < LuckyCharmLevel; i++)
                        {
                            AdditionalLuckCost = Mathf.RoundToInt(AdditionalLuckCost * AdditionalLuckCostMultiplier);
                        }

                        AdditionalLuck = 0 + (AdditionalLuckIncrease * (LuckyCharmLevel - 1));
                    }

                    break;
                case "Coin Purse":
                    CoinPurseLevel = upgrade.UpgradeLevel;

                    if (CoinPurseLevel > 1)
                    {
                        GoldIncreaseCost = 15;
                        for (int i = 1; i < CoinPurseLevel; i++)
                        {
                            GoldIncreaseCost = Mathf.RoundToInt(GoldIncreaseCost * GoldIncreaseCostMultiplier);
                        }

                        GoldIncreasePercentage = 0 + (GoldIncrease * (CoinPurseLevel - 1));
                    }

                    break;
                case "Auto Roller":
                    AutoRollerLevel = upgrade.UpgradeLevel;

                    if (AutoRollerLevel == 1)
                    {
                        AutoRollerIsActive = false;
                    }

                    if (AutoRollerLevel > 1)
                    {
                        AutoRollerIsActive = true;
                        AutoRollerCost = 45;
                        for (int i = 1; i < AutoRollerLevel; i++)
                        {
                            AutoRollerCost = Mathf.RoundToInt(AutoRollerCost * AutoRollerCostMultiplier);
                        }

                        AutoRollerSpeed = 3.0f - (AutoRollerIncrease * (AutoRollerLevel - 1));
                        if (AutoRollerSpeed < 0.25f)
                        {
                            AutoRollerSpeed = 0.25f;
                        }
                    }

                    break;
                case "Haggler":
                    HagglerLevel = upgrade.UpgradeLevel;

                    if (HagglerLevel > 1)
                    {
                        RoundShopDiscountCost = 18;
                        for (int i = 1; i < HagglerLevel; i++)
                        {
                            RoundShopDiscountCost = Mathf.RoundToInt(RoundShopDiscountCost * RoundShopDiscountCostMultiplier);
                        }

                        RoundShopDiscount = 0 + (RoundShopDiscountIncrease * (HagglerLevel - 1));
                    }

                    break;
                case "Final Stretch":
                    FinalStretchLevel = upgrade.UpgradeLevel;

                    if (FinalStretchLevel > 1)
                    {
                        FinalStretchCost = 20;
                        for (int i = 1; i < FinalStretchLevel; i++)
                        {
                            FinalStretchCost = Mathf.RoundToInt(FinalStretchCost * FinalStretchCostMultiplier);
                        }

                        RoundShopDiscount = 0 + (RoundShopDiscountIncrease * (FinalStretchLevel - 1));
                    }

                    break;
                case "Second Chance":
                    SecondChanceLevel = upgrade.UpgradeLevel;

                    if (SecondChanceLevel > 1)
                    {
                        PercentageDotsCarriedOverCost = 15;
                        for (int i = 1; i < SecondChanceLevel; i++)
                        {
                            PercentageDotsCarriedOverCost = Mathf.RoundToInt(PercentageDotsCarriedOverCost * PercentageDotsCarriedOverCostMultiplier);
                        }

                        PercentageDotsCarriedOver = 50 + (PercentageDotsCarriedOverIncrease * (SecondChanceLevel - 1));
                    }
                    break;
            }
        }

        UpdateUpgradeUI();
    }

    public void QuickHands()
    {
        if (CoinsManager.Coins >= RollSpeedCost)
        {
            RollSpeedPercentage += RollSpeedIncrease;

            CoinsManager.SubtractCoins(RollSpeedCost);

            RollSpeedCost = Mathf.RoundToInt(RollSpeedCost * RollSpeedCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Quick Hands");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = QuickHandsLevel;
                }
            });
        }
    }

    public void HeadStart()
    {
        if (CoinsManager.Coins >= StartingDotsCost)
        {
            StartingDots += StartingDotsIncrease;

            CoinsManager.SubtractCoins(StartingDotsCost);

            StartingDotsCost = Mathf.RoundToInt(StartingDotsCost * StartingDotsCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Head Start");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = HeadStartLevel;
                }
            });
        }
    }

    public void DeepPockets()
    {
        if (CoinsManager.Coins >= AdditionalRollBudgetCost)
        {
            AdditionalRollBudget += AdditionalRollBudgetIncrease;

            CoinsManager.SubtractCoins(AdditionalRollBudgetCost);

            AdditionalRollBudgetCost = Mathf.RoundToInt(AdditionalRollBudgetCost * AdditionalRollBudgetCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Deep Pockets");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = DeepPocketsLevel;
                }
            });
        }
    }

    public void LuckyCharm()
    {
        if (CoinsManager.Coins >= AdditionalLuckCost)
        {
            AdditionalLuck += AdditionalLuckIncrease;

            CoinsManager.SubtractCoins(AdditionalLuckCost);

            AdditionalLuckCost = Mathf.RoundToInt(AdditionalLuckCost * AdditionalLuckCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Lucky Charm");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = LuckyCharmLevel;
                }
            });
        }
    }

    public void CoinPurse()
    {
        if (CoinsManager.Coins >= GoldIncreaseCost)
        {
            GoldIncreasePercentage += GoldIncrease;

            CoinsManager.SubtractCoins(GoldIncreaseCost);

            GoldIncreaseCost = Mathf.RoundToInt(GoldIncreaseCost * GoldIncreaseCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Coin Purse");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = CoinPurseLevel;
                }
            });
        }
    }

    public void AutoRoller()
    {
        if (CoinsManager.Coins >= AutoRollerCost)
        {
            AutoRollerSpeed += AutoRollerIncrease;

            CoinsManager.SubtractCoins(AutoRollerCost);

            AutoRollerCost = Mathf.RoundToInt(AutoRollerCost * AutoRollerCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Auto Roller");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = AutoRollerLevel;
                }
            });
        }
    }

    public void Haggler()
    {
        if (CoinsManager.Coins >= RoundShopDiscountCost)
        {
            RoundShopDiscount += RoundShopDiscountIncrease;

            CoinsManager.SubtractCoins(RoundShopDiscountCost);

            RoundShopDiscountCost = Mathf.RoundToInt(RoundShopDiscountCost * RoundShopDiscountCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Haggler");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = HagglerLevel;
                }
            });
        }
    }

    public void FinalStretch()
    {
        if (CoinsManager.Coins >= FinalStretchCost)
        {
            FinalStretchLuck += FinalStretchIncrease;

            CoinsManager.SubtractCoins(FinalStretchCost);

            FinalStretchCost = Mathf.RoundToInt(FinalStretchCost * FinalStretchCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Final Stretch");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = FinalStretchLevel;
                }
            });
        }
    }

    public void SecondChance()
    {
        if (CoinsManager.Coins >= PercentageDotsCarriedOverCost)
        {
            PercentageDotsCarriedOver += PercentageDotsCarriedOverIncrease;

            CoinsManager.SubtractCoins(PercentageDotsCarriedOverCost);

            PercentageDotsCarriedOverCost = Mathf.RoundToInt(PercentageDotsCarriedOverCost * PercentageDotsCarriedOverCostMultiplier);
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Second Chance");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = SecondChanceLevel;
                }
            });
        }
    }


    public void ResetUpgrades()
    {
        RollSpeedPercentage = 0;
        StartingDots = 0;
        AdditionalRollBudget = 0;
        AdditionalLuck = 0;
        GoldIncreasePercentage = 0;
        AutoRollerActive = false;
        AutoRollerSpeed = 3.0f;
        RoundShopDiscount = 0;
        FinalStretchLuck = 0f;
        PercentageDotsCarriedOver = 50;
        CoinsManager.DisplayCoins();
        UpdateUpgradeUI();

        RollSpeedCost = 20;
        StartingDotsCost = 15;
        AdditionalRollBudgetCost = 25;
        AdditionalLuckCost = 25;
        GoldIncreaseCost = 15;
        AutoRollerCost = 45;
        RoundShopDiscountCost = 18;
        FinalStretchCost = 20;
        PercentageDotsCarriedOverCost = 15;

        QuickHandsLevel = 1;
        HeadStartLevel = 1;
        DeepPocketsLevel = 1;
        LuckyCharmLevel = 1;
        CoinPurseLevel = 1;
        AutoRollerLevel = 1;
        HagglerLevel = 1;
        FinalStretchLevel = 1;
        SecondChanceLevel = 1;
    }

    public void UpdateUpgradeUI()
    {
        RollSpeedPercentageUI.text = $"-{RollSpeedPercentage:F1}%";
        RollSpeedCostUI.text = $"£{RollSpeedCost}";

        StartingDotsUI.text = $"+{StartingDots:F1}";
        StartingDotsCostUI.text = $"£{StartingDotsCost}";

        AdditionalRollBudgetUI.text = $"+{AdditionalRollBudget:F1}";
        AdditionalRollBudgetCostUI.text = $"£{AdditionalRollBudgetCost}";

        AdditionalLuckUI.text = $"x{AdditionalLuck:F1}%";
        AdditionalLuckCostUI.text = $"£{AdditionalLuckCost}";

        GoldIncreasePercentageUI.text = $"x{GoldIncreasePercentage:F1}%";
        GoldIncreaseCostUI.text = $"£{GoldIncreaseCost}";

        AutoRollerSpeedUI.text = $"x{AutoRollerSpeed:F1}%";
        AutoRollerCostUI.text = $"£{AutoRollerCost}";

        RoundShopDiscountUI.text = $"x{RoundShopDiscount:F1}%";
        RoundShopDiscountCostUI.text = $"£{RoundShopDiscountCost}";

        FinalStretchLuckUI.text = $"x{FinalStretchLuck:F1}%";
        FinalStretchCostUI.text = $"£{FinalStretchCost}";

        PercentageDotsCarriedOverUI.text = $"x{PercentageDotsCarriedOver:F1}%";
        PercentageDotsCarriedOverCostUI.text = $"£{PercentageDotsCarriedOverCost}";
    }

}
