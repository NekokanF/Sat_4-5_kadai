using UnityEngine;

public class Develop_hide : MonoBehaviour
{
    [SerializeField] GoldText goldText;
    [SerializeField] MaxGoldButton MaxGoldButton;

    [SerializeField] GameObject SoldierHide;
    [SerializeField] GameObject ShielderHide;
    [SerializeField] GameObject ArcherHide;

    [SerializeField] GameObject GoldLevelHide;

    // Update is called once per frame
    void Update()
    {
        if (goldText.CurrentGold >= 50)
        {
            SoldierHide.SetActive(false);
        }
        else
        {
            SoldierHide.SetActive(true);
        }

        if (goldText.CurrentGold >= 80)
        {
            ShielderHide.SetActive(false);
        }
        else
        {
            ShielderHide.SetActive(true);
        }

        if (goldText.CurrentGold >= 100)
        {
            ArcherHide.SetActive(false);
        }
        else
        {
            ArcherHide.SetActive(true);
        }

        if (goldText.CurrentGold >= MaxGoldButton.NextLevelGold)
        {
            GoldLevelHide.SetActive(false);
        }
        else
        {
            GoldLevelHide.SetActive(true);
        }
    }
}
