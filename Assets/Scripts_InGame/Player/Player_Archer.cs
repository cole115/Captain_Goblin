using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Archer : Player_Normal
{

    public GameObject attack_Object;
    [Header("Archer Stat")]
    public int critical;
    public int maxStam;
    public float stamRegen;
    public int attack_stamCons;
    public int skill1_stamCons;
    public int skill2_stamCons;

    public float currStam;
    

    protected override void OnEnable()
    {
        base.OnEnable();
        currStam = maxStam;

        attackBtnCool.staminaCost = attack_stamCons;
        attackBtnCool.archerPlayer = this;

        skillBtn_1Cool.staminaCost = skill1_stamCons;
        skillBtn_1Cool.archerPlayer = this;

        skillBtn_2Cool.staminaCost = skill2_stamCons;
        skillBtn_2Cool.archerPlayer = this;

    }




    protected override void InitializeStat()
    {
        ArchStat stat = GameManager.Inst.upgradeMan.archStat;
        health = stat.health;
        attack = stat.attack;
        skill1_damage = stat.skill1_damage;
        skill2_damage = stat.skill2_damage;
        critical = stat.critical;
        maxStam = stat.stamina;
        stamRegen = stat.stamina_regen;
        attack_stamCons = stat.attack_stamCons;
        skill1_stamCons = stat.skill1_stamCons;
        skill2_stamCons = stat.skill2_stamCons;

        hpBar.InitializeHp(health);
        //critical = 50;

        Debug.Log($"{health}, {attack}, {skill1_damage},{skill2_damage},{critical},{maxStam},{attack_stamCons}," +
            $"{skill1_stamCons},{skill2_stamCons}");


    }
    protected override void Update()
    {
        if (isDead) return;
        if (health <= 0 && !isDead)
        {
            health = 0;
            isDead = true;
            moveSpeed = 0;
            footStepAudioSource.Stop();
            StartCoroutine(IsDead());
            return;
        }

        RegenStamina();
        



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

    private void RegenStamina()
    {
        if (currStam < maxStam) 
        {
            currStam += stamRegen * Time.deltaTime; 
            currStam = Mathf.Min(currStam, maxStam);
        }
    }    

    private void ConsumeStamina(int cost)
    {
        if(currStam >= cost)
        {
            currStam -= cost;
        }

        currStam = Mathf.Max(currStam, 0f);
    }





    protected override IEnumerator PerformAttack()
    {
        if (isActing) yield break;

        if (currStam >= attack_stamCons)
        {
            ConsumeStamina(attack_stamCons);
        }
        else { yield break; }

        isActing = true;
        globalCoolCounter = globalCoolLength;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(globalCoolLength);
        skillBtn_2Cool.SetCool(globalCoolLength);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("2_Attack");


        float actionTime = atkClip.length;
        yield return new WaitForSeconds(actionTime);

        isActing = false;
    }

    protected override void UseAttack()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        attack_Object.GetComponent<Player_Archer_Arrow>().damage = attack;
        attack_Object.GetComponent<Player_Archer_Arrow>().critical = critical;
        Instantiate(attack_Object, shootPos + new Vector2(0,0.1f), Quaternion.identity);
        
    }

    protected override IEnumerator PerformSkill_1()
    {
        if (isActing) yield break;
        if (currStam >= skill1_stamCons)
        {
            ConsumeStamina(skill1_stamCons);
        }
        else { yield break; }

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
        skill1_Object.GetComponent<Player_Archer_Charge>().damage = attack * skill1_damage / 100;
        skill1_Object.GetComponent<Player_Archer_Charge>().critical = critical;

        Instantiate(skill1_Object, shootPos, Quaternion.identity);

    }


    protected override IEnumerator PerformSkill_2()
    {
        if (isActing) yield break;
        if (currStam >= skill2_stamCons)
        {
            ConsumeStamina(skill2_stamCons);
        }
        else { yield break; }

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
        skill2_Object.GetComponent<Player_Archer_Pierce>().damage = attack * skill2_damage / 100;
        skill2_Object.GetComponent<Player_Archer_Pierce>().critical = critical;
        Instantiate(skill2_Object, shootPos, Quaternion.identity);

    }


}
