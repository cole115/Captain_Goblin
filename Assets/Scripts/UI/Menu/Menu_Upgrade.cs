using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Upgrade : MonoBehaviour
{

    Lv_Cost lvCost;
    FoodSpeed_Cost foodSpdCost;
    FoodMax_Cost foodMaxCost;

    public GameObject levelUpPopUp;
    public GameObject jobChangePopUp;
    public GameObject foodSpeedUpPopUp;
    public GameObject foodMaxUpPopUp;

    public AudioClip clickSound;


    [HideInInspector]
    public bool isUpgrading = false;

    int currLv;
    int currFoodSpd;
    int currFoodMax;


    Button[] upgrBtns;


    private Dictionary<string, TextMeshProUGUI> statusText = new();
    private Dictionary<string, TextMeshProUGUI> goldText = new();
    TextMeshProUGUI[] textObject;

    bool isMaxLv = false;
    bool isMaxFoodSpd = false;
    bool isMaxFoodMax = false;


    private void Start()
    {
        upgrBtns = GetComponentsInChildren<Button>();
        textObject = GetComponentsInChildren<TextMeshProUGUI>(); 

        

        lvCost = GameManager.Inst.goldMan.lvCost;
        foodSpdCost = GameManager.Inst.goldMan.foodSpdCost;
        foodMaxCost = GameManager.Inst.goldMan.foodMaxCost;

        currLv = GameManager.Inst.upgradeMan.playerLv;
        currFoodSpd = GameManager.Inst.foodMan.foodSpdLv;
        currFoodMax = GameManager.Inst.foodMan.foodMaxLv;

        CheckMax();

        AttachToStatusText();
        AttachToGoldText();

        Initialize();
    }

    private void CheckMax()
    {
        if (currLv == 20)
            isMaxLv = true;
        else
            isMaxLv = false;
        if (currFoodSpd == 10)
            isMaxFoodSpd = true;
        else
            isMaxFoodSpd = false;
        if (currFoodMax == 10)
            isMaxFoodMax = true;
        else
            isMaxFoodMax = false;

        ManageAllBtn();
    }






    private void Initialize()
    {
        UpdateLvText();
        UpdateFoodSpdText();
        UpdateFoodMaxText();
    }

    private void AttachToStatusText()
    {
        foreach(TextMeshProUGUI textComponent in textObject)
        {
            if(textComponent.name.StartsWith("Stat_"))
            {
                statusText[textComponent.name] = textComponent;
            }
        }
    }

    private void AttachToGoldText()
    {
        foreach (TextMeshProUGUI textComponent in textObject)
        {
            if (textComponent.name.StartsWith("Gold_"))
            {
                goldText[textComponent.name] = textComponent;
            }
        }
    }

    public void LvUpPushed()
    {
        if(!isUpgrading && lvCost.dataArray[currLv].price <= GameManager.Inst.goldMan.Gold)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
            if (currLv == 9)
                jobChangePopUp.SetActive(true);
            else
                levelUpPopUp.SetActive(true);

            isUpgrading = true;

        }
    }

    public void FoodSpdUpPushed()
    {
        if(!isUpgrading && foodSpdCost.dataArray[currFoodSpd].price <= GameManager.Inst.goldMan.Gold)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
            if (currFoodSpd <= 9)
                foodSpeedUpPopUp.SetActive(true);

            isUpgrading = true;
        }
    }

    public void FoodMaxUpPushed()
    {
        if (!isUpgrading && foodMaxCost.dataArray[currFoodMax].price <= GameManager.Inst.goldMan.Gold)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
            if (currFoodMax <= 9)
                foodMaxUpPopUp.SetActive(true);

            isUpgrading = true;
        }
    }

    



    public void UpdateLvText()
    {
        currLv = GameManager.Inst.upgradeMan.playerLv;
        if(currLv >= 1 && currLv <= 20)
        {
            statusText["Stat_PrevLv"].text = currLv.ToString();
            if(currLv != 20)
            {
                //if (lvCost.dataArray[currLv].price <= GameManager.Inst.goldMan.Gold)
                //    UpdateBtnState(0);
                //else
                //    DisableBtn(0);

                statusText["Stat_NextLv"].text = (currLv + 1).ToString();
                goldText["Gold_Lv"].text = string.Format("{0:#,###}",lvCost.dataArray[currLv].price) + "G";
            }
            else
            {
                isMaxLv = true;
                statusText["Stat_NextLv"].text = "---";
                goldText["Gold_Lv"].text = "Max\nLevel!!";
                //DisableBtn(0);
            }
                
        }

    }


    public void UpdateFoodSpdText()
    {
        currFoodSpd = GameManager.Inst.foodMan.foodSpdLv;
        if (currFoodSpd >= 1 && currFoodSpd <= 10)
        {
           
            statusText["Stat_PrevFoodSpd"].text = currFoodSpd.ToString();
            if (currFoodSpd != 10)
            {
                //if (foodSpdCost.dataArray[currFoodSpd].price <= GameManager.Inst.goldMan.Gold)
                //    UpdateBtnState(1);
                //else
                //    DisableBtn(1);


                statusText["Stat_NextFoodSpd"].text = (currFoodSpd + 1).ToString();
                goldText["Gold_FoodSpd"].text = string.Format("{0:#,###}",foodSpdCost.dataArray[currFoodSpd].price) + "G";
            }
            else
            {
                isMaxFoodSpd = true;
                statusText["Stat_NextFoodSpd"].text = "---";
                goldText["Gold_FoodSpd"].text = "Max\nLevel!!";
                //DisableBtn(1);
            }
                
        }
    }


    public void UpdateFoodMaxText()
    {
        currFoodMax = GameManager.Inst.foodMan.foodMaxLv;        
        if (currFoodMax >= 1 && currFoodMax <= 10)
        {

            statusText["Stat_PrevFoodMax"].text = currFoodMax.ToString();
            if (currFoodMax != 10)
            {
                //if (foodMaxCost.dataArray[currFoodMax].price <= GameManager.Inst.goldMan.Gold)
                //    UpdateBtnState(2);
                //else
                //    DisableBtn(2);

                statusText["Stat_NextFoodMax"].text = (currFoodMax + 1).ToString();
                goldText["Gold_FoodMax"].text = string.Format("{0:#,###}",foodMaxCost.dataArray[currFoodMax].price) + "G";
            }                
            else
            {
                isMaxFoodMax = true;
                statusText["Stat_NextFoodMax"].text = "---";
                goldText["Gold_FoodMax"].text = "Max\nLevel!!";
                //DisableBtn(2);
            }
                
        }

    }

    public void EnableBtn(int btnNum)
    {
        upgrBtns[btnNum].interactable = true;
    }

    public void DisableBtn(int btnNum)
    {
        upgrBtns[btnNum].interactable = false;
    }

    public void ManageAllBtn()
    {
        if (isMaxLv || lvCost.dataArray[currLv].price > GameManager.Inst.goldMan.Gold)
            upgrBtns[0].interactable = false;
        else
            upgrBtns[0].interactable = true;


        if (isMaxFoodSpd || foodSpdCost.dataArray[currFoodSpd].price > GameManager.Inst.goldMan.Gold)
            upgrBtns[1].interactable = false;
        else
            upgrBtns[1].interactable = true;


        
        if (isMaxFoodMax || foodMaxCost.dataArray[currFoodMax].price > GameManager.Inst.goldMan.Gold)
            upgrBtns[2].interactable = false;
        else
            upgrBtns[2].interactable = true;
    }

    public void DisableAllBtn()
    {
        for (int i = 0; i < upgrBtns.Length; i++)
        {
            upgrBtns[i].interactable = false;
        }
    }


}
