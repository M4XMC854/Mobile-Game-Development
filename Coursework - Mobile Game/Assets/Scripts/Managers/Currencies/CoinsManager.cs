using TMPro;
using UnityEngine;

public class CoinsManager : MonoBehaviour
{

    public float Coins;
    int CoinsRounded;
    public float CoinMultiplier;
    [SerializeField] TextMeshProUGUI CoinsUI; 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisplayCoins();
    }

    public void AddCoins(int Num)
    {
        Coins = Coins + (Num * CoinMultiplier);
        CoinsRounded = Mathf.RoundToInt(Coins);
        DisplayCoins();
    }

    public void SubtractCoins(int Num)
    {
        Coins = Coins - Num;
        CoinsRounded = Mathf.RoundToInt(Coins);
        DisplayCoins();
    }

    public void DisplayCoins()
    {
        CoinsUI.text = $"£{CoinsRounded}";
    }

    public void ResetCoins()
    {
        Coins = 0;
        CoinsRounded = Mathf.RoundToInt(Coins);
        DisplayCoins();
    }
}
