using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Menu_Unit_Cost : MonoBehaviour
{
    public Unit_Cost unitCostSO;


    public Dictionary<int, int[]> unitCostDic = new();

    private void Awake()
    {

        ApplyUnit();
      



    }

    private void ApplyUnit()
    {
        int unitCount = unitCostSO.dataArray.Length;

        for (int i = 0; i < unitCount; i++)
        {
            unitCostDic[i] = unitCostSO.dataArray[i].lv_Cost;
        }
    }



    public int ReturnPrice(int index, int lv)
    {
        int price;

        price = unitCostDic[index][lv];

        return price;
    }


}
