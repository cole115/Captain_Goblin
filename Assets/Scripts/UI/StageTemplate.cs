using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StageTemplate : MonoBehaviour
{

    //public GameObject stagePage;

    public GameObject leftStage;
    public GameObject rightStage;


    public TextMeshProUGUI areaText;

    int lastStage;
    public int currAreaIndex = 1;
    int clearStage = 20;

    public StageButtons[] stageBtns = new StageButtons[5];

    public AudioClip clickSound;

    //public TextMeshProUGUI[] stageTexts;

    //public Image[] stageLock;
    //public Button[] stageBtns;

    public Animator anim;


    private void Start()
    {
        clearStage = GameManager.Inst.stageMan.clearStage;

        lastStage = GameManager.Inst.stageMan.lastStage;

        if (clearStage == 20)
            clearStage = 19;
        if (lastStage == 20)
            lastStage = 19;

        currAreaIndex = lastStage / 5;     // Áö±ÝÀº 2


        ShowButtons();
        ApplyArea();



    }

    private void ShowButtons()
    {
        if (currAreaIndex == 0)
            leftStage.SetActive(false);
        else if (currAreaIndex == 3)
            rightStage.SetActive(false);
        else
        {
            leftStage.SetActive(true);
            rightStage.SetActive(true);
        }
    }

    public void MovePage(string direction)
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        for (int i = 0; i < 5; i++)  
        {
            stageBtns[i].EmptyEverything();
        }

        if(direction == "LeftPage")
        {
            anim.SetTrigger("GoLeft");
            if(currAreaIndex !=0)
                currAreaIndex--;




            Invoke("ShowButtons",0.5f);
            Invoke("ApplyArea", 0.5f);

        }
        else if(direction == "RightPage") 
        {
            anim.SetTrigger("GoRight");
            if (currAreaIndex != 3)
                currAreaIndex++;

            Invoke("ShowButtons", 0.5f);
            Invoke("ApplyArea",0.5f);
        }
    }


    public void ApplyArea()
    {
        for (int i = 0; i < 5; i++)
        {
            int stageNum = currAreaIndex * 5 + i + 1;
            stageBtns[i].SetNumber(stageNum);
            if (stageNum > clearStage + 1)
            {
                stageBtns[i].LockStage(true);
                stageBtns[i].SetInteractable(false);
            }
            else
            {
                stageBtns[i].LockStage(false);
                stageBtns[i].SetInteractable(true);
            }
            
        }

        areaText.text = "";
        switch (currAreaIndex)
        {
            case 0:
                areaText.text = "Colosseum";
                break;
            case 1:
                areaText.text = "Forest";
                break;
            case 2:
                areaText.text = "Outpost";
                break;
            case 3:
                areaText.text = "Border";
                break;
        }
    }




}
