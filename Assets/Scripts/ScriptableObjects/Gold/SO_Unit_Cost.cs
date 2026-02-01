using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Unit_Cost", menuName = "Scriptable Object/ Unit_Cost", order = 14)]
public class Unit_Cost: ScriptableObject
{
    public Unit_Cost_Data[] dataArray = new Unit_Cost_Data[10];
}

[System.Serializable]
public class Unit_Cost_Data
{
    public int[] lv_Cost = new int[10];
}
