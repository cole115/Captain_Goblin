using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CheckUnlock : MonoBehaviour
{
    public GameObject unlockPopup;

    private Dictionary<int, int> unitUnlockStages = new Dictionary<int, int>()
    {
        { 1, 1 },
        { 2, 2 },
        { 4, 3 },
        { 7, 4 },
        { 9, 5 },
        { 12, 6 },
        { 14, 7 },
        { 16, 8 },
        { 17, 9 }

    };
    private void Start()
    {
        unlockPopup.SetActive(false);
        int clearStage = GameManager.Inst.stageMan.clearStage;

        CheckIfUnlock(clearStage);

    }

    private void CheckIfUnlock(int stage)
    {
        int finalKey = FindFinalKey(stage);
        if (finalKey == -1) return;

        if (unitUnlockStages[finalKey] > GameManager.Inst.unitMan.UnitUnlock)
        {
            GameManager.Inst.unitMan.UnitUnlock = unitUnlockStages[finalKey];
            SaveUnitUnlock();
            Unlock(unitUnlockStages[finalKey]);
        }
    }



    private void Unlock(int unit)
    {
        unlockPopup.GetComponent<Menu_UnlockUnit>().unitIndex = unit - 1;
        unlockPopup.SetActive(true);
    }



    private int FindFinalKey(int lastStage)
    {
        var sortedKeys = unitUnlockStages.Keys.OrderByDescending(key => key);
        foreach(int key in sortedKeys)
        {
            if(key <= lastStage)
            {
                Debug.Log(key);
                return key;
            }
        }
        return -1;
    }

    private void SaveUnitUnlock()
    {
        //SaveData data = new DataBuilder().SetUnitUnlock(GameManager.Inst.unitMan.UnitUnlock).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetUnitUnlock(GameManager.Inst.unitMan.UnitUnlock);
        });
    }
}
