using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screen_Lose : Screen_Win
{
    public override void ShowGold()
    {
        unitGold.text = inGameGold.unitGoldSum.ToString();
    }

    public override void SaveGame()
    {
        //SaveData data = new DataBuilder().SetGold(inGameGold.unitGoldSum).Build();
        //Debug.Log($"저장 내용 : {data.gold}, {data.stgClear}");
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetGold(inGameGold.unitGoldSum);
        });

    }
}
