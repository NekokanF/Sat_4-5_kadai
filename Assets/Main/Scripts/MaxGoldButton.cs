using TMPro;
using UnityEngine;

public class MaxGoldButton : MonoBehaviour
{
    public int NextLevelGold;
    public GoldText goldText;
    public MaxGoldText MaxgoldText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        NextLevelGold = 50;
    }

    public void LevelUp()
    {
        switch (goldText.CurrentLevel)
        {
            case 1:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 80;
                    goldText.LevelUp();
                }
                break;
            case 2:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 110;
                    goldText.LevelUp();
                }
                break;
            case 3:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 150;
                    goldText.LevelUp();
                }
                break;
            case 4:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 190;
                    goldText.LevelUp();
                }
                break;
            case 5:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 270;
                    goldText.LevelUp();
                }
                break;
            case 6:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 360;
                    goldText.LevelUp();
                }
                break;
            case 7:
                if (goldText.CurrentGold >= NextLevelGold)
                {
                    goldText.CurrentGold -= NextLevelGold;
                    NextLevelGold = 450;
                    goldText.LevelUp();
                }
                break;
        }
        MaxgoldText.TextWrite();
    }
}
