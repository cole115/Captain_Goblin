using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_FoodSpdUp : MonoBehaviour
{
    private GraphicRaycaster popupRaycaster;
    public Menu_Upgrade upgrMenu;

    public Animator popupAnim;
    public Animator addStatAnim;

    public AudioClip clickSound;
    public AudioClip lvUpSound;

    private Dictionary<string, TextMeshProUGUI> foodSpdText = new();
    TextMeshProUGUI[] textObject;

    bool isUpgrDone;

    private void OnEnable()
    {
        popupRaycaster =  transform.parent.GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;

        isUpgrDone = false;
        textObject = GetComponentsInChildren<TextMeshProUGUI>();
        addStatAnim.Rebind();

        upgrMenu.DisableAllBtn();


        AttachText();

        SetFoodSpdText();
    }

    private void AttachText()
    {
        foreach(TextMeshProUGUI textComponent in textObject) 
        {
            if(textComponent.name.StartsWith("Food_"))
            {
                foodSpdText[textComponent.name] = textComponent;
            }
        
        }

    }

    private void SetFoodSpdText()
    {
        foodSpdText["Food_CurrFoodSpd"].text = string.Format("{0:#,###}", GameManager.Inst.foodMan.foodSpd);
        foodSpdText["Food_AddFoodSpd"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.foodMan.foodSpdInc);
    }



    // 버튼 등록 함수
    public void FoodSpdLvUp()
    {
        if (isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);
            if (GameManager.Inst.foodMan.foodSpdLv <= 9)
            {
                PayGold();
                GameManager.Inst.foodMan.foodSpdLv += 1;
                GameManager.Inst.foodMan.UpdateFoodSpeed();

                //SaveData data = new DataBuilder().SetFoodSpdLv(GameManager.Inst.foodMan.foodSpdLv).Build();
                //GameManager.Inst.dataMan.Save(data);

                GameManager.Inst.dataMan.SaveUpdatedData(builder =>
                {
                    builder.SetFoodSpdLv(GameManager.Inst.foodMan.foodSpdLv);
                });

                AfterEnhance();
                Invoke("TriggerDisable", 0.5f);
            }

            
        }
        popupRaycaster.enabled = false;


    }
        
    private void PayGold()
    {
        GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.foodSpdCost.dataArray[GameManager.Inst.foodMan.foodSpdLv].price;

        //SaveData data = new DataBuilder().SetGold(GameManager.Inst.goldMan.Gold).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetGold(GameManager.Inst.goldMan.Gold);
        });
    }

    private void AfterEnhance()
    {

        SetFoodSpdText();
        addStatAnim.SetTrigger("Play");
        isUpgrDone = true;
    }





    // 취소 버튼 등록
    public void Cancel()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        isUpgrDone = true;

        TriggerDisable();

        popupRaycaster.enabled = false;
    }


    private void TriggerDisable()
    {
        popupAnim.SetTrigger("Disable");
        
        Invoke("DisablePopup", 0.5f);
    }

    private void DisablePopup()
    {
        upgrMenu.isUpgrading = false;
        upgrMenu.UpdateFoodSpdText();
        upgrMenu.ManageAllBtn();
        
        
        this.gameObject.SetActive(false);
    }

}
