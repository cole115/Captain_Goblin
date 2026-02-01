using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player_Normal",menuName = "Scriptable Object/ PlayerNorm_Data", order = 3)]
public class PlayerNorm_Data : ScriptableObject
{
    public NormLvData[] dataArray;
}


[System.Serializable]
public class NormLvData
{
    public int Normal_Lv;
    public int health;
    public int attack;
    public int skill1_damage;
    public int skill2_damage;
    public int skill1_cooltime;
    public int skill2_cooltime;
}
