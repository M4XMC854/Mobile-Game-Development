using TMPro;
using UnityEngine;

public class RoundManager : MonoBehaviour
{

    [SerializeField] RoundsSO[] Tier1Rounds;
    RoundsSO CurrentRound;
    public int CurrentRoundIndex = 0;
    public int CurrentTierIndex = 0;
    public int SixesRolled;
    public int RollsRemaining;
    [SerializeField] TextMeshProUGUI RollsUI;
    [SerializeField] TextMeshProUGUI SixesUI;
    [SerializeField] TextMeshProUGUI TierRoundText;
    [SerializeField] RoundUpgradeManager RoundUpgradeManager;
    [SerializeField] TierUpgradeManager TierUpgradeManager;
    [SerializeField] CoinsManager CoinsManager;
    [SerializeField] DotsManager DotsManager;

    int StartingDots = 0;
    int AdditionalRollsPurchased = 0;
    int GoldIncreasePercentage = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CurrentRoundIndex = SaveManager.Data.CurrentRoundIndex;
        CurrentTierIndex = SaveManager.Data.CurrentTierIndex;

        SixesRolled = SaveManager.Data.TotalSixes;
        RollsRemaining = SaveManager.Data.RollsRemaining;

        CurrentRound = Tier1Rounds[CurrentRoundIndex];

        if (CurrentRoundIndex == 0 && CurrentTierIndex == 0 && RollsRemaining == 0)
        {
            FirstRound();
        }
        else
        {
            TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";
            RollsUI.text = RollsRemaining.ToString();
            Update6Text();
        }

        AdditionalRollsPurchased = TierUpgradeManager.AdditionalRollBudget;
        GoldIncreasePercentage = TierUpgradeManager.GoldIncreasePercentage;
    }

    void NewRound(bool Victory)
    {
        SixesRolled = 0;
        RollsRemaining = CurrentRound.MaxRolls;
        RollsRemaining += AdditionalRollsPurchased;

        if (Victory == false)
        {
            StartingDots = RoundUpgradeManager.DotsSpent;
        }

        SaveManager.Change(data => { data.TotalSixes = SixesRolled; data.RollsRemaining = RollsRemaining;});

        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";

        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
        DotsManager.StartingDots(StartingDots);
        RoundUpgradeManager.ResetUpgrades();

    }

    // This script takes the predetermined roll and calculates everything the round needs such as how many rolls left, how many sixes theyve rolled and if it should be a new round or not!
    void FirstRound()
    {
        SixesRolled = 0;
        SaveManager.Change(data => { data.TotalSixes = SixesRolled; data.RollsRemaining = RollsRemaining; });

        RollsRemaining = CurrentRound.MaxRolls;
        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";
        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
        RoundUpgradeManager.ResetUpgrades();
    }

    public void ProcessRoll(int Result)
    {
        if (RollsRemaining == 0)
        {
            NewRound(false);
            DotsManager.ResetDots();
            return;
        }

        RollsRemaining--;
        SaveManager.Change(data => { data.RollsRemaining = RollsRemaining;});

        if (Result == 6)
        {
            SixesRolled++;
            SaveManager.Change(data => { data.TotalSixes = SixesRolled; });
        }

        if (Result == 12)
        {
            SixesRolled += 2;
            SaveManager.Change(data => { data.TotalSixes = SixesRolled; });
        }

        RollsUI.text = RollsRemaining.ToString();

        if (SixesRolled >= CurrentRound.TargetSixes)
        {
            GoldIncreasePercentage = TierUpgradeManager.GoldIncreasePercentage;

            CoinsManager.AddCoins((CurrentRound.CoinsRewarded * (100 + GoldIncreasePercentage)) / 100);

            CurrentRoundIndex++;

            SaveManager.Change(data => { data.CurrentRoundIndex = CurrentRoundIndex; data.CurrentTierIndex = CurrentTierIndex; });

            if (CurrentRoundIndex >= Tier1Rounds.Length)
            {
                Debug.Log("All rounds completed!");
                return;
            }

            CurrentRound = Tier1Rounds[CurrentRoundIndex];
            NewRound(true);
            DotsManager.ResetDots();
        }
        
    }

    public void Update6Text()
    {
        SixesUI.text = SixesRolled.ToString() + "/" + CurrentRound.TargetSixes;
    }

    public void AddRolls()
    {
        RollsRemaining += 2;
        RollsUI.text = RollsRemaining.ToString();
    }

 
    public void UpdateRollsText()
    {
        RollsUI.text = RollsRemaining.ToString();
    }

    public void UpdateRoundText()
    {
        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";
    }
}
