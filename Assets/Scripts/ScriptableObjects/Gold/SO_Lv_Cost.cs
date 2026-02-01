using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Lv_Cost", menuName = "Scriptable Object/ Lv_Cost", order = 9)]
public class Lv_Cost : ScriptableObject
{
    public Lv_Cost_Data[] dataArray = new Lv_Cost_Data[20];
}

[System.Serializable]
public class Lv_Cost_Data 
{
    public int price;
}
