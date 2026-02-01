using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Screen_Pause : MonoBehaviour
{
    public PlayManager playManager;
    GraphicRaycaster popupRaycaster;
    public InGameScreen inGameScreen;
    public AudioClip clickSound_1;
    public AudioClip clickSound_2;

    private void OnEnable()
    {
        popupRaycaster = GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;
    }

    public void RestartGame()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound_2);
        Time.timeScale = 1.0f;
        GameManager.Inst.stageMan.MoveScene(SceneManager.GetActiveScene().name, true);
    }

    public void ResturnStageSelect()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound_2);
        GameManager.Inst.audioMan.ChangeBgm(default);
        GameManager.Inst.stageMan.lastStage = playManager.currStage;

        Time.timeScale = 1.0f;
        GameManager.Inst.stageMan.MoveScene("02.StageSelect", true);
    }

    public void OpenSetting()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound_1);
        inGameScreen.OpenSettingScreen();
        popupRaycaster.enabled = false;
    }

    public void CloseScreen()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound_1);
        inGameScreen.ClosePauseScreen();
        popupRaycaster.enabled = false;
    }
}
