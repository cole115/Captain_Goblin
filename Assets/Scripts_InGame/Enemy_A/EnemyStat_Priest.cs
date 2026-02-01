using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStat_Priest : EnemyStat
{
    private LayerMask enemyLayer;
    public GameObject healEffect;


    protected override void OnEnable()
    {
        base.OnEnable();
        enemyLayer = LayerMask.GetMask("Enemy");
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

        Collider2D[] healEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        HealLogic(healEnemies);

        Move();

        if (atkCoolCounter > 0)
        {
            atkCoolCounter -= Time.deltaTime;
        }

        if (atkTarget != null && atkCoolCounter <= 0)
        {
            isWalking = false;
            atkCoolCounter = atkCoolLength;
            animator.SetBool("IsWalking", false);

            animator.SetTrigger("IsAttacking");

        }
        else if (atkTarget == null && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("IsWalking", true);
        }

    }






    protected override void AssignAtkInAnim()
    {
        if (atkClip != null)
        {
            atkClip.events = new AnimationEvent[0];

            // 새 이벤트 추가
            AnimationEvent animEvent = new AnimationEvent
            {
                time = 0.25f,
                functionName = "Heal"
            };
            atkClip.AddEvent(animEvent);

        }
    }



    private void HealLogic(Collider2D[] targets)
    {
        if (targets.Length == 0) return;

        atkTarget = null;
        float lowestRatio = float.MaxValue;

        if (targets.Length == 0) return;
        foreach(Collider2D col in targets) 
        {
            if (col.gameObject == gameObject) continue;

            float? healthRatio = GetTargetHealthRatio(col);
            if(healthRatio != null && healthRatio.Value < 1f && healthRatio.Value < lowestRatio)
            {
                atkTarget = col;
                lowestRatio = healthRatio.Value;
            }

        }

    }    

    
    private float? GetTargetHealthRatio(Collider2D col)
    {
        var bossScript = col.GetComponentInChildren<IEnemyBoss>();
        if(bossScript != null) 
        {
            if(bossScript.Health < bossScript.MaxHealth)
            {
                return (bossScript.Health/bossScript.MaxHealth);
            }
        }
        EnemyStat enemyStat = col.GetComponent<EnemyStat>();
        if (enemyStat != null)
        {
            if (enemyStat.health < enemyStat.maxHealth)
                return (enemyStat.health/enemyStat.maxHealth);
        }

        return null;
    }
    



    private void Heal()
    {
        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Heal, atkAudio);
        if (atkTarget != null) 
        {
            
            if (atkTarget.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    //bossScript.Health += attack;
                    Debug.Log($"{atkTarget.gameObject.name}의 현재 체력 : {bossScript.Health}");
                    bossScript.Health = Mathf.Min(bossScript.Health + attack, bossScript.MaxHealth);
                    Debug.Log($"{atkTarget.gameObject.name}의 체력 {attack}회복!!! 현재 체력 : {bossScript.Health}");
                }               

            }
            else if (atkTarget.CompareTag("Enemy"))
            {
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    //enemyScript.health += attack;
                    Debug.Log($"{atkTarget.gameObject.name}의 현재 체력 : {enemyScript.health}");
                    enemyScript.health = Mathf.Min(enemyScript.health + attack, enemyScript.maxHealth);
                    Debug.Log($"{atkTarget.gameObject.name}의 체력 {attack}회복!!! 현재 체력 : {enemyScript.health}");
                }
            }
            GameObject HealEffect = Instantiate(healEffect, atkTarget.transform.position + new Vector3(0, 0.8f, 0), Quaternion.identity);
            HealEffect.transform.SetParent(atkTarget.transform, true);
            
            GameObject HitEffect = Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0), Quaternion.identity);
            HitEffect.transform.SetParent(atkTarget.transform, true);
        }

    }
}
