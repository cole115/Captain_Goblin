using Assets.PixelFantasy.PixelTileEngine.Scripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    // 플레이어 직업별 Scriptable Object
    public PlayerNorm_Data norm;
    public PlayerWarr_Data warr;
    public PlayerArch_Data arch;
    public PlayerMagi_Data magi;

    // 플레이어의 직업
    public Job currentJob = Job.Normal;


    public NormStat normStat;
    public WarrStat warrStat;
    public ArchStat archStat;
    public MagiStat magiStat;





    [HideInInspector]
    public int playerLv;

    public void Initialize()
    {
        //playerLv = 1;

        //currentJob = Job.Normal;

        normStat = new();
        warrStat = new();
        archStat = new();
        magiStat = new();

        UpdateStat();
    }


    public void LevelUp()
    {
        playerLv += 1;
        UpdateStat();
    }




    private void UpdateStat()
    {
        switch(currentJob)
        {
            case Job.Normal:
                ApplyStat_Normal(playerLv);
                break;
            case Job.Warrior:
                ApplyStat_Warrior(playerLv);
                break;
            case Job.Archer:
                ApplyStat_Archer(playerLv);
                break;
            case Job.Magician:
                ApplyStat_Magician(playerLv);
                break;
        }
    }    


    private void ApplyStat_Normal(int level)
    {
        level -= 1;
        if(level >=0 && level <=8)
        {
            normStat.health = norm.dataArray[level].health;
            normStat.attack = norm.dataArray[level].attack;
            normStat.skill1_damage = norm.dataArray[level].skill1_damage;
            normStat.skill2_damage = norm.dataArray[level].skill2_damage;
            normStat.skill1_cooltime = norm.dataArray[level].skill1_cooltime;
            normStat.skill2_cooltime = norm.dataArray[level].skill2_cooltime;
        }
        else Debug.LogError("잘못된 Normal 레벨입니다");

    }
    private void ApplyStat_Warrior(int level)
    {
        level -= 10;
        if (level >= 0 && level <= 10)
        {
            warrStat.health = warr.dataArray[level].health;
            warrStat.attack = warr.dataArray[level].attack;
            warrStat.skill1_damage = warr.dataArray[level].skill1_damage;
            warrStat.skill2_damage = warr.dataArray[level].skill2_damage;
            warrStat.lifeSteal = warr.dataArray[level].lifeSteal;
            warrStat.skill1_consHp = warr.dataArray[level].skill1_consHp;
            warrStat.skill2_consHp = warr.dataArray[level].skill2_consHp;
        }
        else Debug.LogError("잘못된 Warrior 레벨입니다");
    }
    private void ApplyStat_Archer(int level)
    {
        level -= 10;
        if (level >= 0 && level <= 10)
        {
            archStat.health = arch.dataArray[level].health;
            archStat.attack = arch.dataArray[level].attack;
            archStat.skill1_damage = arch.dataArray[level].skill1_damage;
            archStat.skill2_damage = arch.dataArray[level].skill2_damage;
            archStat.critical = arch.dataArray[level].critical;
            archStat.stamina = arch.dataArray[level].stamina;
            archStat.stamina_regen = arch.dataArray[level].stamina_regen;
            archStat.attack_stamCons = arch.dataArray[level].attack_stamCons;
            archStat.skill1_stamCons = arch.dataArray[level].skill1_stamCons;
            archStat.skill2_stamCons = arch.dataArray[level].skill2_stamCons;
        }
        else Debug.LogError("잘못된 Archer 레벨입니다");

    }
    private void ApplyStat_Magician(int level)
    {
        level -= 10;
        if (level >= 0 && level <= 10)
        {
            magiStat.health = magi.dataArray[level].health;
            magiStat.attack = magi.dataArray[level].attack;
            magiStat.skill1_damage = magi.dataArray[level].skill1_damage;
            magiStat.skill2_damage = magi.dataArray[level].skill2_damage;
            magiStat.skill_coolReduction = magi.dataArray[level].skill_coolReduction;
            magiStat.skill1_cooltime = magi.dataArray[level].skill1_cooltime;
            magiStat.skill2_cooltime = magi.dataArray[level].skill2_cooltime;
        }
        else Debug.LogError("잘못된 Magician 레벨입니다");

    }
}
