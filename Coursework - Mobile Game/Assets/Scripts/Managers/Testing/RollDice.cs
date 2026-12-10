using UnityEngine;

public class RollDice : MonoBehaviour
{
    // This script is used for testing purposes only. It allows the user to roll a specified amount of dice and see the results in the console.

    [SerializeField] int RollAmount = 1000;
    int Outcome;

    [SerializeField] float SixChance = 100f / 6f;

    int SixesRolled;
    int FivesRolled;
    int FoursRolled;
    int ThreesRolled;
    int TwosRolled;
    int OnesRolled;

    int TotalRolls;


    [ContextMenu("Roll Dice")]
    public void Roll()
    {
        Outcome = 0;
        SixesRolled = 0;
        FivesRolled = 0;
        FoursRolled = 0;
        ThreesRolled = 0;
        TwosRolled = 0;
        OnesRolled = 0;
        TotalRolls = 0;

        TotalRolls = RollAmount;

        while (RollAmount > 0)
        {
            RollAmount--;

            float Roll = Random.Range(0f, 100f);

            if (Roll <= SixChance)
            {
                Outcome = 6;
                SixesRolled++;
            }

            else
            {
                Outcome = Random.Range(1, 6);
                switch (Outcome)
                {
                    case 1:
                        OnesRolled++;
                        break;
                    case 2:
                        TwosRolled++;
                        break;
                    case 3:
                        ThreesRolled++;
                        break;
                    case 4:
                        FoursRolled++;
                        break;
                    case 5:
                        FivesRolled++;
                        break;
                }
            }
        }

        Debug.Log($"Ones Rolled: {OnesRolled} Twos Rolled: {TwosRolled} Threes Rolled: {ThreesRolled} Fours Rolled: {FoursRolled} Fives Rolled: {FivesRolled} Sixes Rolled: {SixesRolled}");

        float OnePercentage = (OnesRolled / (float)TotalRolls) * 100f;
        float TwoPercentage = (TwosRolled / (float)TotalRolls) * 100f;
        float ThreePercentage = (ThreesRolled / (float)TotalRolls) * 100f;
        float FourPercentage = (FoursRolled / (float)TotalRolls) * 100f;
        float FivePercentage = (FivesRolled / (float)TotalRolls) * 100f;
        float SixPercentage = (SixesRolled / (float)TotalRolls) * 100f;

        Debug.Log($"One Percentage: {OnePercentage}% Two Percentage: {TwoPercentage}% Three Percentage: {ThreePercentage}% Four Percentage: {FourPercentage}% Five Percentage: {FivePercentage}% Six Percentage: {SixPercentage}%");
    }
}

