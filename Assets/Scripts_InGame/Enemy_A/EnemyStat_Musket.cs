using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStat_Musket : EnemyStat
{
    private Vector2 detectDirection = -Vector2.right;
    private float detectAngle = 60.0f;
    private List<Collider2D> targetList = new();

    GameObject musketFire;
    float fireDuration;

    protected override void OnEnable()
    {
        base.OnEnable();
        musketFire = transform.GetChild(0).gameObject;
        //fireDuration = musketFire.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        fireDuration = 0.05f;
    }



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

        targetList.Clear();
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, allyLayer);
        foreach (Collider2D target in hitAllies)
        {
            Vector2 toTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(detectDirection, toTarget);
            if (angle <= detectAngle / 2)
            {
                targetList.Add(target);
            }
        }
        AttackLogic(targetList.ToArray());

        Move();

        if (atkCoolCounter > 0)
        {
            atkCoolCounter -= Time.deltaTime;
        }
        if (targetList.Count>0 && atkCoolCounter <= 0)
        {
            isWalking = false;
            atkCoolCounter = atkCoolLength;
            animator.SetBool("IsWalking", false);

            animator.SetTrigger("IsAttacking");
        }
        else if (targetList.Count <=0 && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("IsWalking", true);
        }
    }

    protected override void Attack()
    {
        
        StartCoroutine(ShowFire());

        if (atkTarget != null)
        {
            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Musket, atkAudio);

            if (atkTarget.CompareTag("Player"))
            {
                Job playerJob = GameManager.Inst.upgradeMan.currentJob;
                switch (playerJob)
                {
                    case Job.Normal:
                        Player_Normal normScript = atkTarget.GetComponentInChildren<Player_Normal>();
                        if (normScript != null) { normScript.TakeDamage(attack); }
                        break;
                    case Job.Warrior:
                        Player_Warrior warrScript = atkTarget.GetComponentInChildren<Player_Warrior>();
                        if (warrScript != null) { warrScript.TakeDamage(attack); }
                        break;
                    case Job.Archer:
                        Player_Archer archScript = atkTarget.GetComponentInChildren<Player_Archer>();
                        if (archScript != null) { archScript.TakeDamage(attack); }
                        break;
                    case Job.Magician:
                        Player_Magician magiScript = atkTarget.GetComponentInChildren<Player_Magician>();
                        if (magiScript != null) { magiScript.TakeDamage(attack); }
                        break;

                }
            }
            else if (atkTarget.CompareTag("Ally"))
            {
                AllyStat allyScript = atkTarget.GetComponent<AllyStat>();
                if (allyScript != null)
                {
                    allyScript.TakeDamage(attack);
                }
            }
            Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.Euler(0, 180, 0));
        }
        

        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.MusketHit, atkHitAudio);

    }

    IEnumerator ShowFire()
    {
        musketFire.SetActive(true);
        yield return new WaitForSeconds(fireDuration);
        musketFire.SetActive(false);
    }
}

