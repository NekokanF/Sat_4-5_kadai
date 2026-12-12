using TMPro;
using UnityEngine;

public class GoldText : MonoBehaviour
{
    private TMP_Text Goldtext;

    public int MaxLevel;
    public int CurrentLevel;
    public float MaxGold;
    public float CurrentGold;

    void Awake()
    {
        CurrentLevel = 1;
    }
    void Start()
    {
        MaxGold = 200;
        Goldtext = GetComponent<TMP_Text>();
    }

    void Update()
    {
        Goldtext.text = ((int)CurrentGold + "G / ").ToString() + ((int)MaxGold + "G").ToString();
        switch (CurrentLevel)
        {
            case 1:
                CurrentGold += 6 * Time.deltaTime;
                break;
            case 2:
                CurrentGold += 7.5f * Time.deltaTime;
                MaxGold = 300;
                break;
            case 3:
                CurrentGold += 10 * Time.deltaTime;
                MaxGold = 350;
                break;
            case 4:
                CurrentGold += 14 * Time.deltaTime;
                MaxGold = 400;
                break;
            case 5:
                CurrentGold += 18 * Time.deltaTime;
                MaxGold = 450;
                break;
            case 6:
                CurrentGold += 23 * Time.deltaTime;
                MaxGold = 500;
                break;
            case 7:
                CurrentGold += 27 * Time.deltaTime;
                MaxGold = 550;
                break;
            case 8:
                CurrentGold += 33 * Time.deltaTime;
                MaxGold = 600;
                break;
        }

        if (CurrentGold >= MaxGold)
        {
            CurrentGold = MaxGold;
        }
    }

    public void LevelUp()
    {
        if (CurrentLevel >= MaxLevel)
        {
            CurrentLevel += 1;
        }
    }
}
