using JetBrains.Annotations;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public Enemy enemy;
    public Castle castle;
    public Animator animator;
    public LayerMask attack_layer;
    public BoxCollider2D coll;
    public Rigidbody2D rb;

    public int maxhp;                // 体力
    [SerializeField]
    protected int currenthp;         // 現在の体力
    public int KBPhase;              // KB回数
    [SerializeField]
    protected int currentKBPhase;    // 現在のKB回数
    public int atk;                  // 攻撃力

    public int DevelopCost;

    public float attack_length;      // 攻撃距離
    public float attack_cooltime;    // 攻撃クールタイム
    public float attack_cooltimenow; // 現在の攻撃クールタイム
    public float speed;              // 移動速度

    public bool AttackCooldown = true;
    public bool Attacknow = false;
    public bool canMove = true;
    public bool Death = false;
    public bool OnKB = false;


    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currenthp = maxhp;
        currentKBPhase = KBPhase;
        attack_cooltimenow = 0;
    }
    protected virtual void Update()
    {
        if (!OnKB && !Death)
        {
            RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y + 0.5f), Vector2.left, attack_length, attack_layer);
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

    protected virtual void OnAttack()
    {
        Attacknow = true;
        animator.SetBool("1_Move", false);
        animator.SetTrigger("2_Attack");
    }

    public virtual void OnDamage(int damage)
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

    public virtual void Dead_or_Arrive()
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

    protected virtual void KnockBack()
    {
        Debug.Log("KB");
        animator.SetTrigger("3_Damaged");
        rb.AddForce(Vector2.right * 3, ForceMode2D.Impulse);
        OnKB = true;
    }

    public virtual void OnDeath()
    {
        Destroy(gameObject);
    }
}
