using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageButtons : MonoBehaviour
{
    int stageNum;

    TextMeshProUGUI stageText;
    Button stageButton;
    Image stageLock;


    public AudioClip clickSound;

    private void Awake()
    {
        stageButton = GetComponent<Button>();
        stageText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        stageLock = transform.GetChild(1).GetComponent<Image>();

    }

    public void GoToStage()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);

        StageManager stageMan = GameManager.Inst.stageMan;

        stageMan.currentStage = stageNum;
        stageMan.currentArea = (Area)((stageNum - 1) / 5 + 1);
        stageMan.MoveScene("04.InGameStage", true);
        Debug.Log($"{stageNum} 스테이지로 이동");
    }


    public void SetNumber(int number)
    {
        stageText.text = number.ToString();
        stageNum = number;
    }

 


    public void LockStage(bool turnOn)
    {
        stageLock.enabled = turnOn;
    }


    public void SetInteractable(bool turnOn)
    {
        stageButton.interactable = turnOn;
    }


    public void EmptyEverything()
    {
        stageLock.enabled = false;
        stageButton.interactable = false;
        stageText.text = "";
    }
}
