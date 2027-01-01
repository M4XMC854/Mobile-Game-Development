using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    // Save Information
    public long saveCounter;
    public string saveId;
    public long savedAtUnixSeconds;
    public const int CurrentVersion = 1;
    public int version = CurrentVersion;

    public GameSaveData Clone()
    {
        string json = JsonUtility.ToJson(this);
        return JsonUtility.FromJson<GameSaveData>(json);
    }




    // Game Progres
    public int CurrentRoundIndex = 0; 
    public int CurrentTierIndex = 0; 
    public int Dots = 0; 
    public int Coins = 0;
    public int TotalSixes = 0; 
    public int RollsRemaining = 0;
    public int DotsSpent = 0;

    // Upgrades
    public List<UpgradeSaveData> Upgrades = new List<UpgradeSaveData>();

    // Settings
    public bool IsHapticEnabled = true;
    public bool IsSwipeToRollEnabled = true;
}

[Serializable]
public class UpgradeSaveData
{
    public string UpgradeName;
    public int UpgradeLevel;
}