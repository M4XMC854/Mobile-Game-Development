using UnityEngine;

public class ResetGame : MonoBehaviour
{

    [SerializeField] RoundUpgradeManager RoundUpgradeManager;
    [SerializeField] DotsManager DotsManager;
    [SerializeField] RoundManager RoundManager;

    public void Reset()
    {
        SaveManager.Change(data =>
        {
            data.CurrentRoundIndex = 0;
            data.CurrentTierIndex = 0;
            data.Dots = 0;
            data.TotalSixes = 0;
            data.RollsRemaining = 0;
            foreach (var upgrade in data.Upgrades)
            {
                upgrade.UpgradeLevel = 1;
            }
        });

        RoundUpgradeManager.ResetUpgrades();
        DotsManager.ResetDots();
        RoundManager.CurrentRoundIndex = 0;
        RoundManager.CurrentTierIndex = 0;
        RoundManager.SixesRolled = 0;
        RoundManager.Update6Text();
        RoundManager.RollsRemaining = 100;
        RoundManager.UpdateRollsText();
        RoundManager.UpdateRoundText();

    }
}
