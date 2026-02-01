using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player_Archer",menuName = "Scriptable Object/ PlayerArch_Data", order = 5)]
public class PlayerArch_Data : ScriptableObject
{
    public ArchLvData[] dataArray;
}

[System.Serializable]
public class ArchLvData
{
    public int Archer_Lv;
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
