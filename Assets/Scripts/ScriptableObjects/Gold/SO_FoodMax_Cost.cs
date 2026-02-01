using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "FoodMax_Cost", menuName = "Scriptable Object/ FoodMax_Cost", order = 11)]
public class FoodMax_Cost : ScriptableObject
{
    public FoodMax_Cost_Data[] dataArray = new FoodMax_Cost_Data[10];
}

[System.Serializable]
public class FoodMax_Cost_Data
{
    public int price;
}
