using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ExpandableShop : MonoBehaviour
{
    Vector2 StartingPos; 
    Vector2 EndPos; 
    [SerializeField] AnimationCurve AnimationCurve; 
    [SerializeField] GameObject Canvas; 

    RectTransform RectTransform; 
    float EndTime; 
    bool IsOpen = false; 
    [SerializeField] GameObject Dice; 
    [SerializeField] RollManager RollManager;

    bool RoundUpgradeOpen = false;
    bool TierUpgradeOpen = false;
    bool DiceOpen = false;

    [SerializeField] GameObject RoundUpgradeList;
    [SerializeField] GameObject TierUpgradeList;
    [SerializeField] GameObject DiceList;


    void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
        CalculatePositions();

        RoundUpgradeList.SetActive(RoundUpgradeOpen);
        TierUpgradeList.SetActive(TierUpgradeOpen);
        DiceList.SetActive(DiceOpen);
        LastKeyFrame();
    }

    private void Start()
    {
        UnityEngine.Canvas.ForceUpdateCanvases();

        CalculatePositions();

        RectTransform.anchoredPosition = StartingPos;
    }


    public void ToggleShop()
    {
        if (IsOpen == false && RollManager.isRolling == false)
        {
            StartCoroutine(Open());
        }
        else if (IsOpen == true)
        {
            StartCoroutine(Close());
        }
    }

    private IEnumerator Open() 
    {
        float ElapsedTime = 0;
        CalculatePositions(); 
        Dice.SetActive(false); 
        while (ElapsedTime < EndTime)
        {
            RectTransform.anchoredPosition = Vector3.Lerp(StartingPos, EndPos, AnimationCurve.Evaluate(ElapsedTime));
            yield return new WaitForEndOfFrame();
            ElapsedTime += Time.deltaTime;
        }
        IsOpen = true;
    }

    private IEnumerator Close() 
    {
        float ElapsedTime = 0;
        CalculatePositions(); 
        while (ElapsedTime < EndTime)
        {
            RectTransform.anchoredPosition = Vector3.Lerp(EndPos, StartingPos, AnimationCurve.Evaluate(ElapsedTime));
            yield return new WaitForEndOfFrame();
            ElapsedTime += Time.deltaTime;
        }
        Dice.SetActive(true); 
        IsOpen = false;
    }

    // This function uses the parent canvas's size to calculate the shop open and close heights dependant on the canvas height for different screen sizes
    void CalculatePositions()
    {
        RectTransform ParentRect = RectTransform.parent as RectTransform;

        float ParentHeight = ParentRect.rect.height;
        float ShopHeight = RectTransform.rect.height;

        float ClosedVisibleHeight = ParentHeight * 0.14f;
        float OpenVisibleHeight = ParentHeight * 0.75f;

        float AnchorOffset = (ShopHeight - ParentHeight) / 2;

        StartingPos = new Vector2(0, -(ParentHeight + ShopHeight) / 2 + ClosedVisibleHeight);
        EndPos = new Vector2(0, -(ParentHeight + ShopHeight) / 2 + OpenVisibleHeight);
    }

    // Finds the last key frame in the animation curve
    void LastKeyFrame()
    {
        float MaxTime = Mathf.NegativeInfinity;
        foreach (Keyframe Frame in AnimationCurve.keys)
        {
            if(Frame.time > MaxTime) 
            {
                MaxTime = Frame.time; 
            }
        }
        EndTime = MaxTime; 
    }


    // These three functions allow me to toggle between the shop lists when the player clicks on the shop buttons
    public void RoundUpgradeActive()
    {
        RoundUpgradeOpen = true;
        TierUpgradeOpen = false;
        DiceOpen = false;

        RoundUpgradeList.SetActive(RoundUpgradeOpen);
        TierUpgradeList.SetActive(TierUpgradeOpen);
        DiceList.SetActive(DiceOpen);
    }

    public void TierUpgradeActive()
    {
        RoundUpgradeOpen = false;
        TierUpgradeOpen = true;
        DiceOpen = false;

        RoundUpgradeList.SetActive(RoundUpgradeOpen);
        TierUpgradeList.SetActive(TierUpgradeOpen);
        DiceList.SetActive(DiceOpen);
    }

    public void DiceActive()
    {
        RoundUpgradeOpen = false;
        TierUpgradeOpen = false;
        DiceOpen = true;

        RoundUpgradeList.SetActive(RoundUpgradeOpen);
        TierUpgradeList.SetActive(TierUpgradeOpen);
        DiceList.SetActive(DiceOpen);
    }

}
