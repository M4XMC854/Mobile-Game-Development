using TMPro;
using UnityEngine;

// This Script handles the dots currency, which allows players to buy round temporary upgrades!
public class DotsManager : MonoBehaviour
{

    public float Dots;
    int DotsRounded;
    public float DotMultiplier;
    [SerializeField] TextMeshProUGUI DotsUI;


    void Start()
    {
        Dots = SaveManager.Data.Dots;
        DotsRounded = Mathf.RoundToInt(Dots);
        DisplayDots();
    }

    // This function calculates the dots to be awarded to the player based off the predetermined outcome
    public void CalculateDots(int Outcome) 
    {
        Dots = Dots + (Outcome * DotMultiplier);
        DotsRounded = Mathf.RoundToInt(Dots);

        SaveManager.Change(data => data.Dots = DotsRounded);
    }

    public void StartingDots(int Num)
    {
        Dots = Dots + Num;
        DotsRounded = Mathf.RoundToInt(Dots);
        SaveManager.Change(data => data.Dots = DotsRounded);
        DisplayDots();
    }

    public void SubtractDots(int Num)
    {
        Dots = Dots - Num;
        DotsRounded = Mathf.RoundToInt(Dots);

        SaveManager.Change(data => data.Dots = DotsRounded);
        DisplayDots();
    }

    public void DisplayDots()
    {
        DotsUI.text = $"£{DotsRounded}";
    }

    public void ResetDots()
    {
        Dots = 0;
        DotMultiplier = 1;
        DotsRounded = Mathf.RoundToInt(Dots);

        SaveManager.Change(data => data.Dots = DotsRounded);

        DisplayDots();
    }
}
