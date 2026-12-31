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
    public int RollSpeedCost = 40;
    float RollSpeedCostMultiplier = 1.45f;
    public TextMeshProUGUI RollSpeedCostUI;


    [Header("Head Start")]
    public int StartingDots = 0;
    int StartingDotsIncrease = 50;
    public TextMeshProUGUI StartingDotsUI;
    public int StartingDotsCost = 30;
    float StartingDotsCostMultiplier = 1.40f;
    public TextMeshProUGUI StartingDotsCostUI;


    [Header("Deep Pockets")]
    public int AdditionalRollBudget = 0;
    int AdditionalRollBudgetIncrease = 2;
    public TextMeshProUGUI AdditionalRollBudgetUI;
    public int AdditionalRollBudgetCost = 50;
    float AdditionalRollBudgetCostMultiplier = 1.50f;
    public TextMeshProUGUI AdditionalRollBudgetCostUI;


    [Header("Lucky Charm")]
    public float AdditionalLuck = 0;
    float AdditionalLuckIncrease = 0.05f;
    public TextMeshProUGUI AdditionalLuckUI;
    public int AdditionalLuckCost = 50;
    float AdditionalLuckCostMultiplier = 1.50f;
    public TextMeshProUGUI AdditionalLuckCostUI;
    float SixChance;


    [Header("Coin Purse")]
    public int GoldIncreasePercentage = 0;
    int GoldIncrease = 5;
    public TextMeshProUGUI GoldIncreasePercentageUI;
    public int GoldIncreaseCost = 30;
    float GoldIncreaseCostMultiplier = 1.50f;
    public TextMeshProUGUI GoldIncreaseCostUI;


    [Header("Auto Roller")]
    public bool AutoRollerActive = false;
    public float AutoRollerSpeed = 3.0f;
    float AutoRollerIncrease = 0.25f;
    public TextMeshProUGUI AutoRollerSpeedUI;
    public int AutoRollerCost = 90;
    float AutoRollerCostMultiplier = 1.50f;
    public TextMeshProUGUI AutoRollerCostUI;


    [Header("Haggler")]
    public int RoundShopDiscount = 0;
    int RoundShopDiscountIncrease = 3;
    public TextMeshProUGUI RoundShopDiscountUI;
    public int RoundShopDiscountCost = 35;
    float RoundShopDiscountCostMultiplier = 1.45f;
    public TextMeshProUGUI RoundShopDiscountCostUI;


    [Header("Final Stretch")]
    public float FinalStretchLuck = 0f;
    float FinalStretchIncrease = 0.15f;
    public TextMeshProUGUI FinalStretchLuckUI;
    public int FinalStretchCost = 40;
    float FinalStretchCostMultiplier = 1.35f;
    public TextMeshProUGUI FinalStretchCostUI;


    [Header("Second Chance")]
    public int PercentageDotsCarriedOver = 50;
    int PercentageDotsCarriedOverIncrease = 5;
    public TextMeshProUGUI PercentageDotsCarriedOverUI;
    public int PercentageDotsCarriedOverCost = 30;
    float PercentageDotsCarriedOverCostMultiplier = 1.30f;
    public TextMeshProUGUI PercentageDotsCarriedOverCostUI;



    private void Awake()
    {
        UpdateUpgradeUI();
        SixChance = RoundUpgradeManager.SixChance;
    }

    public void QuickHands()
    {
        if (CoinsManager.Coins >= RollSpeedCost)
        {
            RollSpeedPercentage += RollSpeedIncrease;

            CoinsManager.SubtractCoins(RollSpeedCost);

            RollSpeedCost = Mathf.RoundToInt(RollSpeedCost * RollSpeedCostMultiplier);
            UpdateUpgradeUI();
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
