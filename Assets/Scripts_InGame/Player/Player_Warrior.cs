using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player_Warrior : Player_Normal
{

    [Header("WarriorStat")]
    public float lifeSteal;
    public int skill1_consHp;
    public int skill2_consHp;


    private int maxHealth;
    private bool isWin = false;

    protected override void OnEnable()
    {
        attackRange = 3.2f;
        base.OnEnable();
    }


    protected override void InitializeStat()
    {
        WarrStat stat = GameManager.Inst.upgradeMan.warrStat;
        health = stat.health;
        attack = stat.attack;
        skill1_damage = stat.skill1_damage;
        skill2_damage = stat.skill2_damage;
        lifeSteal = stat.lifeSteal;
        skill1_consHp = stat.skill1_consHp;
        skill2_consHp = stat.skill2_consHp;

        maxHealth = health;
        hpBar.InitializeHp(maxHealth);

        Debug.Log($"{health}, {attack}, {skill1_damage},{skill2_damage},{lifeSteal},{skill1_consHp},{skill2_consHp}");

        
        

    }

    protected override void Update()
    {
        if (isDead) return;
        if (health <= 0 && !isDead)
        {
            if (isWin) return;
                health = 0;
                isDead = true;
                moveSpeed = 0;
                footStepAudioSource.Stop();
                StartCoroutine(IsDead());
                return;            
        }



        if (globalCoolCounter > 0)
        {
            globalCoolCounter -= Time.deltaTime;
        }

        if (!isBtnPressed && !isActing && !isDead)
        {
            moveHorizontal = Input.GetAxisRaw("Horizontal");
            if (moveHorizontal != 0)
            {
                animator.SetBool("1_Move", true);
            }
            else
            {
                animator.SetBool("1_Move", false);
                footStepAudioSource.Stop();
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && globalCoolCounter <= 0)
        {
            StartCoroutine(PerformAttack());
        }

        if (Input.GetKeyDown(KeyCode.Q) && globalCoolCounter <= 0)
        {
            StartCoroutine(PerformSkill_1());
        }

        if (Input.GetKeyDown(KeyCode.E) && globalCoolCounter <= 0)
        {
            StartCoroutine(PerformSkill_2());
        }
    }
    



    protected override void UseAttack()
    {
        Collider2D atkTarget = null;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(parentTransform.position, attackRange, enemyLayer);

        Debug.Log($"탐지된 오브젝트 수: {hitEnemies.Length}");
        foreach (var enemy in hitEnemies)
        {
            Debug.Log($"탐지된 적: {enemy.gameObject.name}, 레이어: {LayerMask.LayerToName(enemy.gameObject.layer)}");
        }




        if (hitEnemies.Length > 0)
        {
            atkTarget = hitEnemies[Random.Range(0, hitEnemies.Length)];
        }

        if (atkTarget != null)
        {
            if (atkTarget.CompareTag("Base"))
            {
                EnemyBase baseScript = atkTarget.GetComponent<EnemyBase>();
                if (baseScript != null)
                {
                    baseScript.TakeDamage(attack);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(-6.0f, 2.5f, 0) + ((Vector3)Random.insideUnitCircle), Quaternion.identity);
            }
            else if (atkTarget.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    bossScript.TakeDamage(attack);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }
            else if (atkTarget.CompareTag("Enemy"))
            {
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(attack);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayImportantSfx(atkHitAudio);


            if (!isDead)
            {
                int heal = (int)(attack * lifeSteal / 100);     // 레벨 11일 경우 10000 * 5.5 /100=550 
                health += heal;
                hpBar.HealHp(heal);
                if (health >= maxHealth)
                    health = maxHealth;
                    
            }
                
        }
        ChangeDirection(moveHorizontal);


        Debug.Log($"현재 체력 {health}");
    }

    protected override IEnumerator PerformSkill_1()
    {
        if (isActing) yield break;

        isActing = true;
        globalCoolCounter = globalCoolLength;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(globalCoolLength);
        skillBtn_2Cool.SetCool(globalCoolLength);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("7_Skill_1");

        


        float actionTime = skillClip_1.length;

        yield return new WaitForSeconds(actionTime);

        isActing = false;
    }

    protected override void UseSkill_1()
    {
        StartCoroutine(mainCamera.SkillZoom());

        shootPos = parentTransform.GetChild(1).transform.position;

        skill1_Object.GetComponent<Player_Warrior_Heavy>().damage = attack * skill1_damage / 100;
        var skillObj = Instantiate(skill1_Object, shootPos + new Vector2(1.4f,0), Quaternion.identity);

        StartCoroutine(WaitForBossHpCheck(skillObj.GetComponent<Player_Warrior_Heavy>(), skill1_consHp));

    }

    protected override IEnumerator PerformSkill_2()
    {
        if (isActing) yield break;

        isActing = true;
        globalCoolCounter = globalCoolLength;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(globalCoolLength);
        skillBtn_2Cool.SetCool(globalCoolLength);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("8_Skill_2");




        float actionTime = skillClip_2.length;

        yield return new WaitForSeconds(actionTime);

        isActing = false;
    }

    protected override void UseSkill_2()
    {
        StartCoroutine(mainCamera.SkillZoom());

        shootPos = parentTransform.GetChild(1).transform.position;

        skill2_Object.GetComponent<Player_Warrior_Quake>().damage = attack * skill2_damage / 100;
        var skillObj = Instantiate(skill2_Object, shootPos + new Vector2(2.4f, 1.2f), Quaternion.identity);

        StartCoroutine(WaitForBossHpCheck(skillObj.GetComponent<Player_Warrior_Quake>(), skill2_consHp));
    }

   
   

    IEnumerator WaitForBossHpCheck(MonoBehaviour effectScript, int skillCost)
    {
        if (effectScript is Player_Warrior_Heavy heavyEffect)
        {
            while (!heavyEffect.isProcessed)
            {
                yield return null;
            }

            if(heavyEffect.isBossDead)
            {
                isWin = true;
                yield break;
            }

        }
        else if(effectScript is Player_Warrior_Quake quakeEffect)
        {
            while(!quakeEffect.isProcessed)
            {
                yield return null;
            }

            if(quakeEffect.isBossDead)
            {
                isWin = true;
                yield break;
            }

        }
        WarrSkillUsed(skillCost);
    }


    private void WarrSkillUsed(int skillCost)
    {

        StartCoroutine(hpBar.DamageHpBar(skillCost));
        health -= skillCost;

    }

}


