using TMPro;
using UnityEngine;

public class RoundManager : MonoBehaviour
{

    [SerializeField] RoundsSO[] Tier1Rounds;
    RoundsSO CurrentRound;
    public int CurrentRoundIndex = 0;
    public int CurrentTierIndex = 0;
    public int SixesRolled;
    public int RollsUsed;
    public int RollsRemaining;
    [SerializeField] TextMeshProUGUI RollsUI;
    [SerializeField] TextMeshProUGUI SixesUI;
    [SerializeField] TextMeshProUGUI TierRoundText;
    [SerializeField] RoundUpgradeManager RoundUpgradeManager;
    [SerializeField] TierUpgradeManager TierUpgradeManager;
    [SerializeField] CoinsManager CoinsManager;
    [SerializeField] DotsManager DotsManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CurrentRoundIndex = SaveManager.Data.CurrentRoundIndex;
        CurrentTierIndex = SaveManager.Data.CurrentTierIndex;

        SixesRolled = SaveManager.Data.TotalSixes;
        RollsUsed = SaveManager.Data.CurrentRolls;

        CurrentRound = Tier1Rounds[CurrentRoundIndex];

        if (CurrentRoundIndex == 0 && CurrentTierIndex == 0 && RollsUsed == 0)
        {
            FirstRound();
        }
        else
        {
            RollsRemaining = CurrentRound.MaxRolls - RollsUsed;
            TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";
            RollsUI.text = RollsRemaining.ToString();
            Update6Text();
        }
    }

    void NewRound()
    {
        SixesRolled = 0;
        RollsUsed = 0;
        RollsRemaining = CurrentRound.MaxRolls;

        SaveManager.Change(data => { data.TotalSixes = SixesRolled; data.CurrentRolls = RollsUsed;});

        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";

        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
        RoundUpgradeManager.ResetUpgrades();

    }

    // This script takes the predetermined roll and calculates everything the round needs such as how many rolls left, how many sixes theyve rolled and if it should be a new round or not!
    void FirstRound()
    {
        SixesRolled = 0;
        RollsUsed = 0;
        SaveManager.Change(data => { data.TotalSixes = SixesRolled; data.CurrentRolls = RollsUsed; });

        RollsRemaining = CurrentRound.MaxRolls;
        TierRoundText.text = $"Tier {CurrentTierIndex + 1} Round {CurrentRoundIndex + 1}";
        RollsUI.text = RollsRemaining.ToString();
        Update6Text();
        RoundUpgradeManager.ResetUpgrades();
    }

    public void ProcessRoll(int Result)
    {
        if (RollsUsed == CurrentRound.MaxRolls)
        {
            NewRound();
            DotsManager.ResetDots();
            return;
        }

        RollsUsed++;
        SaveManager.Change(data => { data.CurrentRolls = RollsUsed;});
        RollsRemaining--;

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
            CoinsManager.AddCoins(CurrentRound.CoinsRewarded);

            CurrentRoundIndex++;

            SaveManager.Change(data => { data.CurrentRoundIndex = CurrentRoundIndex; data.CurrentTierIndex = CurrentTierIndex; });

            if (CurrentRoundIndex >= Tier1Rounds.Length)
            {
                Debug.Log("All rounds completed!");
                return;
            }

            CurrentRound = Tier1Rounds[CurrentRoundIndex];
            NewRound();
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
