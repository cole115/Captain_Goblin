using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

[System.Serializable]
public class NormStat
{
    public int level;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;

    public int skill1_cooltime;
    public int skill2_cooltime;

}

[System.Serializable]
public class WarrStat
{
    public int level;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;

    public float lifeSteal;
    public int skill1_consHp;
    public int skill2_consHp;
}

[System.Serializable]
public class ArchStat 
{
    public int level;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;

    public int critical;
    public int stamina;
    public float stamina_regen;
    public int attack_stamCons;
    public int skill1_stamCons;
    public int skill2_stamCons;

}

[System.Serializable]
public class MagiStat
{
    public int level;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;

    public int skill_coolReduction;
    public int skill1_cooltime;
    public int skill2_cooltime;
}