using UnityEditor;
using UnityEngine;
using System.IO;

[CreateAssetMenu(fileName = "EnemyUnitData", menuName = "Scriptable Object/ EnemyUnitData", order = 2)]
public class EnemyUnitData : ScriptableObject
{
    public int index;
    public string unitID;
    public string unitName;
    public int health;
    public int attack;
    public float speed;
    public float atkCool;
    public float range;   

}
