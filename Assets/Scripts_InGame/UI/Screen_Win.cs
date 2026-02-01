using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Screen_Win : MonoBehaviour
{
    public PlayManager playManager;
    public InGameGold inGameGold;
    public AudioClip finishSound;
    public AudioClip clickSound;

    [Header("Gold Text")]
    public TextMeshProUGUI stageGold;
    public TextMeshProUGUI unitGold;
    public TextMeshProUGUI totalGold;

    protected virtual void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(finishSound);
        GameManager.Inst.goldMan.Gold += inGameGold.ReturnTotalGold();
        ShowGold();
    }




    public virtual void ShowGold()
    {
        stageGold.text = inGameGold.stageGold.ToString();
        unitGold.text = inGameGold.unitGoldSum.ToString();
        totalGold.text = inGameGold.ReturnTotalGold().ToString();
        
    }
    public virtual void RestartGame()
    {
        
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        GameManager.Inst.audioMan.ChangeBgm(playManager.currArea);
        
        SaveGame();
        Time.timeScale = 1.0f;
        GameManager.Inst.stageMan.MoveScene(SceneManager.GetActiveScene().name, true);
    }
    public virtual void ReturnStageSelect()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        GameManager.Inst.audioMan.ChangeBgm(default);

        SaveGame();
        Time.timeScale = 1.0f;
        GameManager.Inst.stageMan.lastStage = playManager.currStage;
        GameManager.Inst.stageMan.MoveScene("02.StageSelect", true);
    }

    public virtual void SaveGame()
    {
        //SaveData data = new DataBuilder().SetStgClear(CompareClearStage()).SetGold(inGameGold.ReturnTotalGold()).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetStgClear(CompareClearStage())
                    .SetGold(inGameGold.ReturnTotalGold());
        });
    }


    private int CompareClearStage()
    {
        int stageNum = playManager.currStage;

        if (stageNum > GameManager.Inst.stageMan.clearStage)
        {
            GameManager.Inst.stageMan.clearStage = stageNum;
        }
        return GameManager.Inst.stageMan.clearStage;
    }

}
