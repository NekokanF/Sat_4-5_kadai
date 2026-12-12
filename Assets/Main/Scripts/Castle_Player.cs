using UnityEngine;

public class Castle_Player : Castle
{
    public override void OnDamage(int damage)
    {
        HP -= damage;
        HP = Mathf.Max(HP, 0);
        if (HP <= 0)
        {
            Destroy();
        }
    }

    public override void Destroy()
    {
        Defeat.SetActive(true);
    }
}
