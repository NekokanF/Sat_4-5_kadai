using Unity.VisualScripting;
using UnityEngine;

public class Soldier : Unit
{
    protected override void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currenthp = maxhp;
        currentKBPhase = KBPhase;
        attack_cooltimenow = 0;
    }
    protected override void Update()
    {
        if (!OnKB && !Death)
        {
            var hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 0.5f), Vector2.left, attack_length, attack_layer);
            {
                if (hit.collider)
                {
                    enemy = hit.collider.GetComponent<Enemy>();
                    castle = hit.collider.GetComponent<Castle>();
                    canMove = false;
                }
                else
                {
                    enemy = null;
                    castle = null;
                    canMove = true;
                }
            }


            // 移動
            if (canMove)
            {
                animator.SetBool("1_Move", true);
                transform.Translate(Vector2.left * speed * Time.deltaTime);
            }
            else
            {
                animator.SetBool("1_Move", false);
            }

            if (!canMove && !Attacknow && AttackCooldown)
            {
                OnAttack();
            }
            else if (!canMove && !Attacknow && !AttackCooldown)
            {
                animator.Play("IDLE");
            }

            if (!AttackCooldown)
            {
                attack_cooltimenow += Time.deltaTime;
                if (attack_cooltimenow > attack_cooltime)
                {
                    AttackCooldown = true;
                    attack_cooltimenow = 0;
                }
            }

            Debug.DrawRay(new Vector2(transform.position.x, transform.position.y + 0.5f), Vector2.left * attack_length, Color.red);
        }
    }

    protected override void OnAttack()
    {
        Attacknow = true;
        animator.SetBool("1_Move", false);
        animator.SetTrigger("2_Attack");
    }

    public override void OnDamage(int damage)
    {
        currenthp -= damage;
        currenthp = Mathf.Max(currenthp, 0);

        int newPhase = Mathf.CeilToInt((float)currenthp / maxhp * KBPhase);

        if (newPhase < currentKBPhase)
        {
            currentKBPhase = newPhase;
            KnockBack();
        }

        if (currenthp <= 0)
        {
            Death = true;
            animator.SetTrigger("4_Death");
            animator.SetBool("isDeath", true);
            coll.enabled = false;
            Invoke("OnDeath", 2f);
        }
    }

    public override void Dead_or_Arrive()
    {
        if (currenthp <= 0)
        {
            Death = true;
            animator.SetTrigger("4_Death");
            animator.SetBool("isDeath", true);
            coll.enabled = false;
            Invoke("OnDeath", 2f);
        }
    }

    protected override void KnockBack()
    {
        Debug.Log("KB");
        animator.SetTrigger("3_Damaged");
        rb.AddForce(Vector2.right * 3, ForceMode2D.Impulse);
        OnKB = true;
    }

    public override void OnDeath()
    {
        Destroy(gameObject);
    }
}
