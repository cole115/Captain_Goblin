using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FoodSpeed_Cost", menuName = "Scriptable Object/ FoodSpeed_Cost", order = 10)]
public class FoodSpeed_Cost : ScriptableObject
{
    public FoodSpeed_Cost_Data[] dataArray = new FoodSpeed_Cost_Data[10];
}

[System.Serializable]
public class FoodSpeed_Cost_Data 
{
    public int price;
}

