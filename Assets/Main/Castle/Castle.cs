using UnityEngine;

public class Castle : MonoBehaviour
{
    public int HP;
    public GameObject Defeat;
    public GameObject Win;

    public virtual void OnDamage(int damage)
    {
        HP -= damage;
        HP = Mathf.Max(HP, 0);
        if (HP <= 0)
        {
            Destroy();
        }
    }

    public virtual void Destroy()
    {
       
    }
}
