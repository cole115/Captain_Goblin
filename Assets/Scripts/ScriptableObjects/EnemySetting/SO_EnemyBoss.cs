using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossStat", menuName = "Scriptable Object/ BossStat", order = 13)]
public class BossStat : ScriptableObject
{
    public string bossName;
    public int health;
    public int attack;
    public float speed;
    public int atkRange;
    public int atkCool;
    public int skillDmg;
    public int skillCount;
}
