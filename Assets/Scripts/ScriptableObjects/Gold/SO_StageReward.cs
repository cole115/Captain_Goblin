using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StageReward", menuName = "Scriptable Object/ StageReward", order = 12)]
public class StageReward : ScriptableObject
{
    public StageRewardData[] dataArray = new StageRewardData[20];
}

[System.Serializable]
public class StageRewardData
{
    public int clearReward;
    public int unitReward;
}
