using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyPattern", menuName = "Scriptable Object/ EnemyPattern_Data", order = 8)]
public class EnemyPattern_Data : ScriptableObject
{
    public PatternData[] dataArray;
}

[System.Serializable]
public class PatternData
{
    public int pattern;
    public int unitIndex;
    public string unitName;
    public int quantity;
}
