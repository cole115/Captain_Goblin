using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldManager : MonoBehaviour
{
    private int _gold;
    public int Gold
    {
        get { return _gold;}
        set
        {
            _gold = Mathf.Clamp(value, 0, 999999);
        }
    }

    public Lv_Cost lvCost;
    public FoodSpeed_Cost foodSpdCost;
    public FoodMax_Cost foodMaxCost;


    public void Initialize()
    {
        //Gold = 800000;

        
    }





}
