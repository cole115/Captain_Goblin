using UnityEditor;
using UnityEngine;
using System.IO;


[CreateAssetMenu(fileName = "AllyUnitData", menuName = "Scriptable Object/ AllyUnitData", order = 1)]
public class AllyUnitData : ScriptableObject
{
    public int index;
    public string unitID;
    public string unitName;
    public int health;
    public int attack;
    public int inc_Hp;
    public int inc_Atk;
    public float speed;
    public float atkCool;
    public float range;   // range 어떻게 할지 생각해봐야함. 프로그래밍 상의 표시 방법
    public int cost;
    public int smnCool;



}


