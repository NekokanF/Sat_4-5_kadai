using TMPro;
using UnityEngine;

public class MaxGoldText : MonoBehaviour
{
    public MaxGoldButton MaxGoldButton;
    public GoldText goldText;
    TMP_Text text;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = ("LV:" + goldText.CurrentLevel + "<size=30>\nNext Requiers Gold:</size>" + "<size=30>\n" + MaxGoldButton.NextLevelGold + "G</size>");
    }

    public void TextWrite()
    {
        text.text = ("LV:" + goldText.CurrentLevel + "<size=30>\nNext Requiers Gold:</size>" + "<size=30>\n" + MaxGoldButton.NextLevelGold + "G</size>");
        if (goldText.CurrentLevel >= 8)
        {
            text.text = ("LV:MAX");
        }
    }
}
