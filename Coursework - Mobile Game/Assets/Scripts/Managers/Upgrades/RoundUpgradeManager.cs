using TMPro;
using UnityEditor.Overlays;
using UnityEngine;


/*
    This script handles the entire round upgrade system,
    including the upgrade levels, costs, and effects on the game.

    It also handles the saving and loading of round upgrades,
    to allow for players to pickup, progress and continue whenever they'd like

    Functions are easy to understand. Upgrade named functions handle that specific upgrade,
    when the player presses that specific upgrade button.
*/


public class RoundUpgradeManager : MonoBehaviour
{
    [SerializeField] DotsManager DotsManager;
    [SerializeField] RoundManager RoundManager;


    [Header("Weighted Dots")]
    public float WeightedDotsMultiplier = 1f;
    float WeightedDotsIncrease = 0.08f;
    public float SixChance;
    public TextMeshProUGUI WeightedDotsMultiplierUI;
    public float WeightedDotsCost = 20f;
    float WeightedDotsCostMultiplier = 1.3f;
    public TextMeshProUGUI WeightedDotsCostUI;
    public int WeightedDotsLevel = 1;


    [Header("Spare Rolls")]
    public int ExtraRolls = 0;
    int ExtraRollsIncrease = 2;
    public TextMeshProUGUI SpareRollsIncreaseUI;
    public float SpareRollsCost = 40f;
    float SpareRollsCostMultiplier = 1.35f;
    public TextMeshProUGUI SpareRollsCostUI;
    public int SpareRollsLevel = 1;


    [Header("Tip Over")]
    public int TipOverPercentage = 0;
    int TipOverIncrease = 1;
    public TextMeshProUGUI TipOverPercentageUI;
    public float TipOverCost = 75f;
    float TipOverCostMultiplier = 1.45f;
    public TextMeshProUGUI TipOverCostUI;
    public int TipOverLevel = 1;


    [Header("Twin Six")]
    public int TwinSixPercentage = 0;
    int TwinSixIncrease = 1;
    public TextMeshProUGUI TwinSixPercentageUI;
    public float TwinSixCost = 90f;
    float TwinSixCostMultiplier = 1.5f;
    public TextMeshProUGUI TwinSixCostUI;
    public int TwinSixLevel = 1;


    [Header("Dots Boost")]
    public float DotsBoostMultiplier = 1f;
    float DotsBoostIncrease = 0.5f;
    public TextMeshProUGUI DotsBoostMultiplierUI;
    public float DotsBoostCost = 15f;
    float DotsBoostCostMultiplier = 1.22f;
    public TextMeshProUGUI DotsBoostCostUI;
    public int DotsBoostLevel = 1;

    public int DotsSpent = 0;

    private void Awake()
    {
        // Saving Upgrade for first time
        if (SaveManager.Data.Upgrades.Count == 0)
        {
            SaveManager.Change(data =>
            {
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Weighted Dots", UpgradeLevel = WeightedDotsLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Spare Rolls", UpgradeLevel = SpareRollsLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Tip Over", UpgradeLevel = TipOverLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Twin Six", UpgradeLevel = TwinSixLevel });
                data.Upgrades.Add(new UpgradeSaveData { UpgradeName = "Dots Boost", UpgradeLevel = DotsBoostLevel });
            });
        }

        // Loading the saved data for the upgrades
        foreach (var upgrade in SaveManager.Data.Upgrades)
        {
            switch (upgrade.UpgradeName)
            {
                case "Weighted Dots":
                    WeightedDotsLevel = upgrade.UpgradeLevel;

                    if (WeightedDotsLevel > 1)
                    {
                        WeightedDotsCost = 20f;
                        for (int i = 1; i < WeightedDotsLevel; i++)
                        {
                            WeightedDotsCost = Mathf.RoundToInt(WeightedDotsCost * WeightedDotsCostMultiplier);
                        }

                        WeightedDotsMultiplier = 1f + (WeightedDotsIncrease * (WeightedDotsLevel - 1));
                    }

                    break;
                case "Spare Rolls":
                    SpareRollsLevel = upgrade.UpgradeLevel;

                    if (SpareRollsLevel > 1)
                    {
                        SpareRollsCost = 40f;
                        for (int i = 1; i < SpareRollsLevel; i++)
                        {
                            SpareRollsCost = Mathf.RoundToInt(SpareRollsCost * SpareRollsCostMultiplier);
                        }

                        ExtraRolls = 0 + (ExtraRollsIncrease * (SpareRollsLevel - 1));
                    }

                    break;
                case "Tip Over":
                    TipOverLevel = upgrade.UpgradeLevel;

                    if (TipOverLevel > 1)
                    {
                        TipOverCost = 50f;
                        for (int i = 1; i < TipOverLevel; i++)
                        {
                            TipOverCost = Mathf.RoundToInt(TipOverCost * TipOverCostMultiplier);
                        }

                        TipOverPercentage = 0 + (TipOverIncrease * (TipOverLevel - 1));
                    }

                    break;
                case "Twin Six":
                    TwinSixLevel = upgrade.UpgradeLevel;

                    if (TwinSixLevel > 1)
                    {
                        TwinSixCost = 90f;
                        for (int i = 1; i < TwinSixLevel; i++)
                        {
                            TwinSixCost = Mathf.RoundToInt(TwinSixCost * TwinSixCostMultiplier);
                        }

                        TwinSixPercentage = 0 + (TwinSixIncrease * (TwinSixLevel - 1));
                    }

                    break;
                case "Dots Boost":
                    DotsBoostLevel = upgrade.UpgradeLevel;

                    if (DotsBoostLevel > 1)
                    {
                        DotsBoostCost = 15f;
                        for (int i = 1; i < DotsBoostLevel; i++)
                        {
                            DotsBoostCost = Mathf.RoundToInt(DotsBoostCost * DotsBoostCostMultiplier);
                        }

                        DotsBoostMultiplier = 1f + (DotsBoostIncrease * (DotsBoostLevel - 1));
                    }
                    DotsManager.DotMultiplier = DotsBoostMultiplier;

                    break;
                case "Dots Spent":
                    DotsSpent = SaveManager.Data.DotsSpent;
                    break;
            }
        }
        SixChance = 100f / 6f * WeightedDotsMultiplier;
        UpdateUpgradeUI();
    }

    public void WeightedDots()
    {
        if (DotsManager.Dots >= WeightedDotsCost)
        {
            WeightedDotsMultiplier += WeightedDotsIncrease;
            SixChance = 100f / 6f * WeightedDotsMultiplier;

            DotsManager.SubtractDots(Mathf.RoundToInt(WeightedDotsCost));
            DotsManager.DisplayDots();

            DotsSpent += Mathf.RoundToInt(WeightedDotsCost);
            SaveManager.Change(data => { data.DotsSpent = DotsSpent; });

            WeightedDotsCost = Mathf.RoundToInt(WeightedDotsCost * WeightedDotsCostMultiplier);
            WeightedDotsLevel++;    
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Weighted Dots");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = WeightedDotsLevel;
                }
            });
        }
    }

    public void SpareRolls()
    {
        if (DotsManager.Dots >= SpareRollsCost)
        {
            ExtraRolls += ExtraRollsIncrease;

            DotsManager.SubtractDots(Mathf.RoundToInt(SpareRollsCost));
            DotsManager.DisplayDots();

            DotsSpent += Mathf.RoundToInt(SpareRollsCost);
            SaveManager.Change(data => { data.DotsSpent = DotsSpent; });

            SpareRollsCost = Mathf.RoundToInt(SpareRollsCost * SpareRollsCostMultiplier);
            RoundManager.AddRolls();
            SpareRollsLevel++;
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Spare Rolls");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = SpareRollsLevel;
                }
            });
        }
    }

    public void TipOver()
    {
        if (DotsManager.Dots >= TipOverCost)
        {
            TipOverPercentage += TipOverIncrease;

            DotsManager.SubtractDots(Mathf.RoundToInt(TipOverCost));
            DotsManager.DisplayDots();

            DotsSpent += Mathf.RoundToInt(TipOverCost);
            SaveManager.Change(data => { data.DotsSpent = DotsSpent; });

            TipOverCost = Mathf.RoundToInt(TipOverCost * TipOverCostMultiplier);
            TipOverLevel++;
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Tip Over");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = TipOverLevel;
                }
            });
        }
    }

    public void TwinSix()
    {
        if (DotsManager.Dots >= TwinSixCost)
        {
            TwinSixPercentage += TwinSixIncrease;

            DotsManager.SubtractDots(Mathf.RoundToInt(TwinSixCost));
            DotsManager.DisplayDots();

            DotsSpent += Mathf.RoundToInt(TwinSixCost);
            SaveManager.Change(data => { data.DotsSpent = DotsSpent; });

            TwinSixCost = Mathf.RoundToInt(TwinSixCost * TwinSixCostMultiplier);
            TwinSixLevel++;
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Twin Six");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = TwinSixLevel;
                }
            });
        }
    }

    public void DotsBoost()
    {
        if (DotsManager.Dots >= DotsBoostCost)
        {
            DotsBoostMultiplier += DotsBoostIncrease;
            DotsManager.DotMultiplier = DotsBoostMultiplier;

            DotsManager.SubtractDots(Mathf.RoundToInt(DotsBoostCost));
            DotsManager.DisplayDots();

            DotsSpent += Mathf.RoundToInt(DotsBoostCost);
            SaveManager.Change(data => { data.DotsSpent = DotsSpent; });

            DotsBoostCost = Mathf.RoundToInt(DotsBoostCost * DotsBoostCostMultiplier);
            DotsBoostLevel++;
            UpdateUpgradeUI();

            SaveManager.Change(data =>
            {
                var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Dots Boost");
                if (upgrade != null)
                {
                    upgrade.UpgradeLevel = DotsBoostLevel;
                }
            });
        }  

    }

    public void ResetUpgrades()
    {
        WeightedDotsMultiplier = 1f;
        SixChance = 100f / 6f * WeightedDotsMultiplier;
        ExtraRolls = 0;
        TipOverPercentage = 0;
        TwinSixPercentage = 0;
        DotsBoostMultiplier = 1f;

        WeightedDotsCost = 20f;
        SpareRollsCost = 40f;
        TipOverCost = 75f;
        TwinSixCost = 90f;
        DotsBoostCost = 15f;

        WeightedDotsLevel = 1;
        SpareRollsLevel = 1;
        TipOverLevel = 1;
        TwinSixLevel = 1;
        DotsBoostLevel = 1;

        DotsSpent = 0;

        SaveManager.Change(data =>
        {
            var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Weighted Dots");
            if (upgrade != null)
            {
                upgrade.UpgradeLevel = WeightedDotsLevel;
            }
        });

        SaveManager.Change(data =>
        {
            var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Spare Rolls");
            if (upgrade != null)
            {
                upgrade.UpgradeLevel = SpareRollsLevel;
            }
        });

        SaveManager.Change(data =>
        {
            var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Tip Over");
            if (upgrade != null)
            {
                upgrade.UpgradeLevel = TipOverLevel;
            }
        });

        SaveManager.Change(data =>
        {
            var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Twin Six");
            if (upgrade != null)
            {
                upgrade.UpgradeLevel = TwinSixLevel;
            }
        });

        SaveManager.Change(data =>
        {
            var upgrade = data.Upgrades.Find(SavedUpgrade => SavedUpgrade.UpgradeName == "Dots Boost");
            if (upgrade != null)
            {
                upgrade.UpgradeLevel = DotsBoostLevel;
            }
        });

        DotsManager.ResetDots();
        UpdateUpgradeUI();
    }

    public void UpdateUpgradeUI()
    {
        WeightedDotsMultiplierUI.text = $"x{SixChance:F2}%";
        WeightedDotsCostUI.text = $"£{WeightedDotsCost}";

        SpareRollsIncreaseUI.text = $"+{ExtraRolls}";
        SpareRollsCostUI.text = $"£{SpareRollsCost}";

        TipOverPercentageUI.text = $"{TipOverPercentage}%";
        TipOverCostUI.text = $"£{TipOverCost}";

        TwinSixPercentageUI.text = $"{TwinSixPercentage}%";
        TwinSixCostUI.text = $"£{TwinSixCost}";

        DotsBoostMultiplierUI.text = $"x{DotsBoostMultiplier:F1}";
        DotsBoostCostUI.text = $"£{DotsBoostCost}";
    }

}
