using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainScreenButtons : MonoBehaviour
{
    public AudioClip clickSound;

    public void Goto_StageSelect()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("02.StageSelect");

    }


    public void Goto_Setting()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("03.Setting");
    }

    public void Goto_Exit()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;

        #else
            Application.Quit();
                
        #endif
    }

    //private void GotoHome_Android()
    //{
    //    AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
    //    activity.Call<bool>("moveTaskToBack", true);
    //}

    public void FullUpgrade()
    {
        
        GameManager gameMan = GameManager.Inst;
        gameMan.audioMan.PlayImportantSfx(clickSound);

        gameMan.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetStgClear(20)
                    .SetUnitUnlock(9)
                    .SetPlayerLv(1)
                    .SetJob(Job.Normal)
                    .SetFoodSpdLv(1)
                    .SetFoodMaxLv(1)
                    .SetUnitLv(new int[] { 1, 1, 1, 1, 1, 1, 1, 1, 1 })
                    .SetGold(500000)
                    .SetBgmVol(0.5f)
                    .SetSfxVol(0.5f);
        });

        gameMan.LoadGame();
        gameMan.InitializeManagers();
        Debug.Log("풀업그레이드 저장 완료");
    }



}
