using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player_Warrior",menuName = "Scriptable Object/ PlayerWarr_Data", order = 4)]
public class PlayerWarr_Data : ScriptableObject
{
    public WarrLvData[] dataArray;
}

[System.Serializable]
public class WarrLvData
{
    public int Warrior_Lv;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;
    public float lifeSteal;
    public int skill1_consHp;
    public int skill2_consHp;
}