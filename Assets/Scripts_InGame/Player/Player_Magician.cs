using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Magician : Player_Normal
{
    public GameObject attack_Object;
    [Header("Magician Stat")]
    public int skill_coolReduction;

    protected override void InitializeStat()
    {
        MagiStat stat = GameManager.Inst.upgradeMan.magiStat;
        health = stat.health;
        attack = stat.attack;
        skill1_damage = stat.skill1_damage;
        skill2_damage = stat.skill2_damage;
        skill_coolReduction = stat.skill_coolReduction;
        skill1_cooltime = stat.skill1_cooltime;
        skill2_cooltime = stat.skill2_cooltime;

        hpBar.InitializeHp(health);
        SetNewCool();

        Debug.Log($"{health}, {attack}, {skill1_damage},{skill2_damage},{skill_coolReduction},{skill1_cooltime},{skill2_cooltime}");
    }

    private void SetNewCool()
    {
        skill1_cooltime = skill1_cooltime * (100 - skill_coolReduction) / 100;
        skill2_cooltime = skill2_cooltime * (100 - skill_coolReduction) / 100;

        Debug.Log($"½ºÅ³1 ÄðÅ¸ÀÓ : {skill1_cooltime}, ½ºÅ³2 ÄðÅ¸ÀÓ : {skill2_cooltime}");
    }


    protected override void UseAttack()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        attack_Object.GetComponent<Player_Magician_Cold>().damage = attack;
        Instantiate(attack_Object, shootPos, Quaternion.identity);
    }

    protected override void UseSkill_1()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill1_Object.GetComponent<Player_Magician_Fire>().damage = attack * skill1_damage / 100;
        Instantiate(skill1_Object, shootPos + new Vector2(0,0.2f), Quaternion.identity);
    }

    protected override void UseSkill_2()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill2_Object.GetComponent<Player_Magician_Lightning>().damage = attack * skill2_damage / 100;
        Instantiate(skill2_Object, shootPos + new Vector2(0, 0.2f), Quaternion.identity);
    }
}
