using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitManager : MonoBehaviour
{

    public AllyUnitData[] unitDatas;

    private int _unitUnlock;
    public int UnitUnlock
    {
        get { return _unitUnlock; }
        set
        {
            _unitUnlock = Mathf.Clamp(value, 0, 9);
        }
    }

    public bool readyToUnlock;
    

    [HideInInspector]
    public List<int> unitLv = new();


    public List<int> ally_hp = new();
    public List<int> ally_atk = new();
    public List<float> ally_spd = new();
    public List<float > ally_atkCool = new();
    public List<float> ally_range = new();
    public List<int> ally_cost = new();
    public List<int> ally_smnCool = new();


    public void Initialize()
    {
        //UnitUnlock = 0;

        //unitDatas 받아와야됨
        if (unitDatas == null)
            Debug.LogError("AllyUnitData 없음");


        //for (int i = 0; i < unitDatas.Length; i++)
        //{
        //    unitLv.Add(1);
        //}


        if (unitDatas != null)
        {
            for (int i = 0; i < unitDatas.Length; i++)
            {
                ally_hp.Add(unitDatas[i].health);
                ally_atk.Add(unitDatas[i].attack);
                ally_spd.Add(unitDatas[i].speed);
                ally_atkCool.Add(unitDatas[i].atkCool);
                ally_range.Add(unitDatas[i].range);
                ally_cost.Add(unitDatas[i].cost);
                ally_smnCool.Add(unitDatas[i].smnCool);
            }
        }

    }



    public void newHp(int index)
    {
        int ori = unitDatas[index].health;
        int inc = unitDatas[index].inc_Hp;
        int result = ori + (unitLv[index]-1) * inc;
        if (unitLv[index] == 10)
            result += unitDatas[index].inc_Hp;
        ally_hp[index] = result;
    }

    public void newAtk(int index)
    {
        int ori = unitDatas[index].attack;
        int inc = unitDatas[index].inc_Atk;
        int result = ori + ( unitLv[index]-1) * inc;
        if (unitLv[index] == 10)
            result += unitDatas[index].inc_Atk;
        ally_atk[index] = result;
    }



    public string ReturnName(int index)
    {
        string name = null;
        switch (index)
        {
            case 0: name = "고블린 전사"; break;
            case 1: name = "고블린 주술사"; break;
            case 2: name = "오크 전사"; break;
            case 3: name = "엘프 궁수"; break;
            case 4: name = "리자드맨"; break;
            case 5: name = "미노타우로스"; break;
            case 6: name = "웨어울프"; break;
            case 7: name = "데몬"; break;
            case 8: name = "만티코어"; break;
        }


        return name;
    }

}

