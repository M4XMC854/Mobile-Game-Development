using UnityEngine;
using UnityEngine.Audio;


public class SettingsManager : MonoBehaviour
{

    [SerializeField] GameObject SettingsUI; 
    [SerializeField] GameObject MainUI; 
    [SerializeField] GameObject VolumeSlider; 
    [SerializeField] GameObject HapticFeedback; 
    [SerializeField] GameObject SwipeRoll;
    [SerializeField] GameObject Dice;

    public bool HapticEnabled;
    public bool SwipeRollEnabled; 

    [SerializeField] AudioMixer AudioMixer; 
    [SerializeField] RollInput RollInputScript;
    [SerializeField] HapticManager HapticManager;
    [SerializeField] RollManager RollManager;

    // Load Saved settings from data
    void Start()
    {
        SwipeRollEnabled = SaveManager.Data.IsSwipeToRollEnabled;
        HapticEnabled = SaveManager.Data.IsHapticEnabled;

        HapticManager.SetHaptics(HapticEnabled);

        SwipeRoll.GetComponent<UnityEngine.UI.Toggle>().isOn = SwipeRollEnabled;
        HapticFeedback.GetComponent<UnityEngine.UI.Toggle>().isOn = HapticEnabled;

        RollInputScript.UpdateSwipeStatus();
    }

    public void OpenSettings()
    {
        if (RollManager.isRolling == false)
        {
            SettingsUI.SetActive(true);
            MainUI.SetActive(false);
            RollInputScript.enabled = false;
            Dice.SetActive(false);
        }
    }

    public void CloseSettings()
    {
        SettingsUI.SetActive(false); 
        MainUI.SetActive(true ); 
        RollInputScript.enabled = true; 
        Dice.SetActive(true); 
    }

    public void SetVolume()
    {
        float Volume = VolumeSlider.GetComponent<UnityEngine.UI.Slider>().value; 
        float DB = Mathf.Log10(Mathf.Clamp(Volume, 0.0001f, 1f)) * 20f; 
        AudioMixer.SetFloat("MasterVolume", DB); 
    }

    public void SetHapticFeedback()
    {
        HapticEnabled = HapticFeedback.GetComponent<UnityEngine.UI.Toggle>().isOn;

        HapticManager.SetHaptics(HapticEnabled);

        SaveManager.Change(data => data.IsHapticEnabled = HapticEnabled);
    }

    public void SetSwipeRoll()
    {
        SwipeRollEnabled = SwipeRoll.GetComponent<UnityEngine.UI.Toggle>().isOn; 

        RollInputScript.UpdateSwipeStatus(); 

        SaveManager.Change(data => data.IsSwipeToRollEnabled = SwipeRollEnabled);
    }
}

