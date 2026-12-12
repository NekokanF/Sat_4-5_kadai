using UnityEngine;

public class Anim_Player : MonoBehaviour
{
    [SerializeField] Unit unit;
    [SerializeField] Castle castle;
    [SerializeField] GameObject effect;

    public void AttackStart()
    {

    }
    public void AttackEnd()
    {
        unit.Attacknow = false;
        unit.AttackCooldown = false;
    }
    public void Attack()
    {
        castle = unit.castle;
        if (unit.enemy != null)
        {
            unit.enemy.OnDamage(unit.atk);
            Instantiate(effect, new Vector3(unit.enemy.transform.position.x, unit.enemy.transform.position.y + 0.5f, 0f), Quaternion.identity);
        }
        else if (castle != null)
        {
            castle.OnDamage(unit.atk);
            Instantiate(effect, new Vector3(castle.transform.position.x, castle.transform.position.y + 0.5f, 0f), Quaternion.identity);
        }
    }

    public void StartKnockBack()
    {
        unit.Attacknow = false;
        unit.coll.enabled = false;
    }

    public void EndKnockBack()
    {
        Debug.Log("End");
        unit.coll.enabled = true;
        unit.rb.linearVelocity = Vector2.zero;
        unit.OnKB = false;
        unit.Dead_or_Arrive();
    }
}
