using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class EnemyStat_Bow : EnemyStat
{
    private bool isTargetDetected = false;
    private Vector2 detectDirection = -Vector2.right;
    private float detectAngle = 60.0f;

    public GameObject arrowObject;


    protected override void Update()
    {
        if (isDead) return;

        if (health <= 0 && !isDead)
        {
            gameObject.layer = 0;
            isDead = true;
            isWalking = false;
            animator.SetTrigger("IsDead");
            DropGold();

            Destroy(gameObject, 1.2f);
        }

        if (health >= maxHealth)
            health = maxHealth;


        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position + new Vector3(0, 0.6f, 0), attackRange, allyLayer);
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
            atkCoolCounter = atkCoolLength;
            animator.SetBool("IsWalking", false);

            animator.SetTrigger("IsAttacking");
        }
        else if (!isTargetDetected && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("IsWalking", true);
        }
    }

    protected override void Attack()
    {
        Vector2 shootPos = transform.position + new Vector3(0, 0.6f,0);
        arrowObject.GetComponent<Enemy_Arrow>().damage = attack;
        Instantiate(arrowObject, shootPos, Quaternion.identity);
        
    }

}
