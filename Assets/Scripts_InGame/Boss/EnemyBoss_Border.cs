using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss_Border : EnemyBoss_Colosseum
{
    private bool isTargetDetected = false;

    public GameObject attack_Object;
    public GameObject skill_Object;

    protected override void InitializeStat()
    {
        base.InitializeStat();
        skillCount = 1;
    }

    protected override void Update()
    {
        if (isDead) return;

        if (health <= 0 && !isDead)
        {
            health = 0;
            isDead = true;
            isWalking = false;
            StartCoroutine(IsDead());
            return;
        }

        if (health >= maxHealth)
            health = maxHealth;

        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position + new Vector3(0, 0.6f, 0), atkRange, allyLayer);
        isTargetDetected = false;

        foreach (Collider2D target in hitAllies)
        {
            Vector2 toTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(detectDirection, toTarget);
            if (angle <= detectAngle / 2)
            {
                isTargetDetected = true;
                break;
            }

        }

        Move();
        if (atkCoolCounter > 0)
        {
            atkCoolCounter -= Time.deltaTime;
        }
        if (isTargetDetected && atkCoolCounter <= 0)
        {
            isWalking = false;
            atkCoolCounter = atkCool;
            animator.SetBool("1_Move", false);
            if (skillNum < skillCount)
            {
                animator.SetTrigger("2_Attack");
            }
            else
            {
                animator.SetTrigger("7_Skill");
                skillNum = 0;
            }
        }
        else if (!isTargetDetected && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("1_Move", true);
        }


    }

    public override void Attack()
    {
        if (skillNum < skillCount)
            skillNum += 1;

        shootPos = parentTransform.GetChild(1).transform.position;
        attack_Object.GetComponent<Boss_Border_Star>().damage = attack;
        Instantiate(attack_Object, shootPos, Quaternion.identity);
    }


    public override void Skill()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill_Object.GetComponent<Boss_Border_Tornado>().damage = attack * skillDmg / 100;
        Instantiate(skill_Object, shootPos + new Vector2(0,0.6f), Quaternion.identity);
    }


}
