using UnityEngine;

public class Develop : MonoBehaviour
{
    public GoldText goldText;

    [SerializeField] GameObject dev_place;
    [SerializeField] GameObject Soldier;
    [SerializeField] GameObject Shielder;
    [SerializeField] GameObject Archer;

    public void OnDevelop1()
    {
        if (goldText.CurrentGold >= 50)
        {
            goldText.CurrentGold -= 50;
            Instantiate(Soldier, dev_place.transform.position, Quaternion.identity);
        }
    }
    public void OnDevelop2()
    {
        if (goldText.CurrentGold >= 80)
        {
            goldText.CurrentGold -= 80;
            Instantiate(Shielder, dev_place.transform.position, Quaternion.identity);
        }   
    }
    public void OnDevelop3()
    {
        if (goldText.CurrentGold >= 100)
        {
            goldText.CurrentGold -= 100;
            Instantiate(Archer, dev_place.transform.position, Quaternion.identity);
        }   
    }
    public void OnDevelop4()
    {
        if (goldText.CurrentGold >= 150)
        {
            goldText.CurrentGold -= 150;
        }
    }
}
