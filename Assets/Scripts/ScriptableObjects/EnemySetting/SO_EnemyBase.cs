using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBase", menuName = "Scriptable Object/ EnemyBase", order = 7)]
public class EnemyBase_Data : ScriptableObject
{
    public BaseLvData[] dataArray = new BaseLvData[20];
}

[System.Serializable]
public class BaseLvData
{
    public int Hp;
}
