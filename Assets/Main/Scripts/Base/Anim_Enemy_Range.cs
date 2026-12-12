using System.Linq;
using UnityEngine;

public class Anim_Enemy_Range : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] Castle castle;
    [SerializeField] GameObject effect;
    [SerializeField] Collider2D[] results = new Collider2D[64];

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
        results = Physics2D.OverlapBoxAll(new Vector2(transform.position.x + 0.7f, transform.position.y + 0.7f), new Vector2(1f, 1f), 0f, enemy.attack_layer);
        RangeAttack(results);
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            new Vector2(transform.position.x + 0.7f, transform.position.y + 0.7f),
            new Vector3(1f, 1f, 0f)
        );
    }

    public void RangeAttack(Collider2D[] results)
    {
        for (int i = 0; i < results.Length; i++)
        {
            if (results[i] == null) continue;

            if (results[i].TryGetComponent<Castle>(out Castle castle))
            {
                castle.OnDamage(enemy.atk);
                Instantiate(effect,castle.transform.position + new Vector3(0, 0.5f, 0),Quaternion.identity);
            }
            if (results[i].TryGetComponent<Unit>(out Unit unit))
            {
                unit.OnDamage(enemy.atk);
                Instantiate(effect,unit.transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
            }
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
