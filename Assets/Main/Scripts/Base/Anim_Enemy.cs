using UnityEngine;

public class Anim_Enemy : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] Castle castle;
    [SerializeField] GameObject effect;

    public void AttackStart()
    {

    }
    public void AttackEnd()
    {
        enemy.Attacknow = false;
        enemy.AttackCooldown = false;
    }
    public void Attack()
    {
        castle = enemy.castle;
        if (enemy.unit != null)
        {
            enemy.unit.OnDamage(enemy.atk);
            Instantiate(effect, new Vector3(enemy.unit.transform.position.x, enemy.unit.transform.position.y + 0.5f, 0f), Quaternion.identity);
        }
        else if (castle != null)
        {
            castle.OnDamage(enemy.atk);
            Instantiate(effect, new Vector3(castle.transform.position.x, castle.transform.position.y + 0.5f, 0f), Quaternion.identity);
        }
    }
    public void StartKnockBack()
    {
        enemy.Attacknow = false;
        enemy.coll.enabled = false;
    }

    public void EndKnockBack()
    {
        enemy.coll.enabled = true;
        enemy.rb.linearVelocity = Vector2.zero;
        enemy.OnKB = false;
        enemy.Dead_or_Arrive();
    }
}
