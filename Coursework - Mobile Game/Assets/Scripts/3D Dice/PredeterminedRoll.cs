using UnityEngine;

public class PredeterminedRoll : MonoBehaviour
{
    int Outcome;
    [SerializeField] RoundUpgradeManager RoundUpgradeManager;

    public int Roll()
    {
        float Roll = Random.Range(0f, 100f);

        if (Roll <= RoundUpgradeManager.SixChance)
        {
            Outcome = 6;
        }

        else
        {
            Outcome = Random.Range(1, 6);
        }

        if (Outcome == 6)
        {
            float TwinSixRoll = Random.Range(0, 100);
            if (TwinSixRoll <= RoundUpgradeManager.TwinSixPercentage)
            {
                Debug.Log("TwinSix Rolled");
                Outcome = 12;
            }
        }

        if (Outcome == 5)
        {
            float TipOverRoll = Random.Range(0, 100);
            if (TipOverRoll <= RoundUpgradeManager.TipOverPercentage)
            {
                Debug.Log("TipOver Rolled");
                Outcome = 6;
            }
        }

        return Outcome;
    }

}
