using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InGameGold : MonoBehaviour
{
    public StageReward stageReward;

    public int currStage;
    public int unitGold;
    public int stageGold;

    public int unitGoldSum;

    public void InitInGameGold()
    {
        unitGoldSum = 0;
        unitGold = stageReward.dataArray[currStage - 1].unitReward;
        stageGold = stageReward.dataArray[currStage - 1].clearReward;
    }


    public void AddGold()
    {
        unitGoldSum += unitGold;
        Debug.Log($"ÇöÀç °ñµå : {unitGoldSum}");
    }

    public int ReturnTotalGold()
    {
        int totalGold = stageGold + unitGoldSum;
        return totalGold;
    }
}
