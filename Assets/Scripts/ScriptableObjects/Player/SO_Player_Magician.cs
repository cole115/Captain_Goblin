using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player_Magician",menuName = "Scriptable Object/ PlayerMagi_Data", order = 6)]
public class PlayerMagi_Data : ScriptableObject
{
    public MagiLvData[] dataArray;
}

[System.Serializable]
public class MagiLvData
{
    public int Magician_Lv;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;
    public int skill_coolReduction;
    public int skill1_cooltime;
    public int skill2_cooltime;
}
