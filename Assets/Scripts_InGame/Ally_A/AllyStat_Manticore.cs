using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllyStat_Manticore : AllyStat
{
    private bool isTargetDetected = false;
    private Vector2 detectDirection = Vector2.right;
    private float detectAngle = 90.0f;

    Ally_Flare flareEffect;

    protected override void OnEnable()
    {
        base.OnEnable();
        flareEffect = transform.GetChild(0).GetComponent<Ally_Flare>();
        flareEffect.gameObject.SetActive(false);
    }

    protected override void Update()
    {
        if (isDead) return;
        if (playManager.isGameLose) return;

        if (health <= 0 && !isDead)
        {
            gameObject.layer = 0;
            isDead = true;
            isWalking = false;
            animator.SetTrigger("IsDead");

            Destroy(gameObject, 1.2f);
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position , attackRange, enemyLayer);
        isTargetDetected = false;

        foreach (Collider2D target in hitEnemies)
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
        StartCoroutine(ShowFlare());
    }

    IEnumerator ShowFlare()
    {
        flareEffect.gameObject.SetActive(true);
        float flareTime = flareEffect.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(flareTime);
        flareEffect.gameObject.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // 감지 방향과 각도를 시각화
        Gizmos.color = Color.red;
        Vector3 direction = Quaternion.Euler(0, 0, -detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position, transform.position + direction * attackRange);
        direction = Quaternion.Euler(0, 0, detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position, transform.position + direction * attackRange);
    }


}
