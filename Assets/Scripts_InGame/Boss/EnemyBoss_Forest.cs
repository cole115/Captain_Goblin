using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss_Forest : EnemyBoss_Colosseum
{
    //private Vector2 detectDirection = -Vector2.right;
    //private float detectAngle = 60.0f;

    private bool isTargetDetected = false;

    public GameObject attack_Object;
    public GameObject skill_Object;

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

        foreach(Collider2D target in hitAllies)
        {
            Vector2 toTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(detectDirection, toTarget);
            if(angle <= detectAngle / 2) 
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
        else if(!isTargetDetected && atkCoolCounter<=0)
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
        attack_Object.GetComponent<Boss_Forest_Arrow>().damage = attack;
        Instantiate(attack_Object, shootPos + new Vector2(0,0.1f), Quaternion.identity);

    }

    public override void Skill()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill_Object.GetComponent<Boss_Forest_Rampage>().damage = attack * skillDmg / 100;

        StartCoroutine(SkillCoroutine(shootPos));
    }


    
    IEnumerator SkillCoroutine(Vector2 pos)
    {
        int skillArrowCount = 0;
        while(skillArrowCount <=20)
        {
            pos = shootPos;
            pos = SetRandomShootPos(pos);
            Instantiate(skill_Object, pos, Quaternion.identity);
            skillArrowCount++;  
                
            yield return new WaitForSeconds(0.05f);
        }        
    }


    private Vector2 SetRandomShootPos(Vector2 pos)
    {
        Vector2 offset = Random.insideUnitCircle; // 원형 내부의 임의의 위치 
        return pos + new Vector2(0, offset.y); // y축만 적용
    }







    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + new Vector3(0, 0.6f, 0), atkRange);

        // 감지 방향과 각도를 시각화
        Gizmos.color = Color.red;
        Vector3 direction = Quaternion.Euler(0, 0, -detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position + new Vector3(0, 0.6f, 0), transform.position + new Vector3(0, 0.6f, 0) + direction * atkRange);
        direction = Quaternion.Euler(0, 0, detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position + new Vector3(0, 0.6f, 0), transform.position + new Vector3(0, 0.6f, 0) + direction * atkRange);
    }


}
