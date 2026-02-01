using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_FoodMaxUp : MonoBehaviour
{
    private GraphicRaycaster popupRaycaster;
    public Menu_Upgrade upgrMenu;

    public Animator popupAnim;
    public Animator addStatAnim;


    public AudioClip clickSound;
    public AudioClip lvUpSound;


    private Dictionary<string, TextMeshProUGUI> foodMaxText = new();
    TextMeshProUGUI[] textObject;

    bool isUpgrDone;

    private void OnEnable()
    {
        popupRaycaster = transform.parent.GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;

        isUpgrDone = false;
        textObject = GetComponentsInChildren<TextMeshProUGUI>();
        addStatAnim.Rebind();

        upgrMenu.DisableAllBtn();


        AttachText();

        SetFoodMaxText();
    }

    private void AttachText()
    {
        foreach (TextMeshProUGUI textComponent in textObject)
        {
            if (textComponent.name.StartsWith("Food_"))
            {
                foodMaxText[textComponent.name] = textComponent;
            }

        }

    }

    private void SetFoodMaxText()
    {
        foodMaxText["Food_CurrFoodMax"].text = string.Format("{0:#,###}", GameManager.Inst.foodMan.foodMax);


        if(GameManager.Inst.foodMan.foodMaxLv < 9)
            foodMaxText["Food_AddFoodMax"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.foodMan.foodMaxInc);
        else if (GameManager.Inst.foodMan.foodMaxLv == 9)
            foodMaxText["Food_AddFoodMax"].text = "+" + 300;

    }



    // 버튼 등록 함수
    public void FoodMaxLvUp()
    {
        if (isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);
            if (GameManager.Inst.foodMan.foodMaxLv <= 9)
            {
                PayGold();
                GameManager.Inst.foodMan.foodMaxLv += 1;
                GameManager.Inst.foodMan.UpdateFoodMax();

                //SaveData data = new DataBuilder().SetFoodMaxLv(GameManager.Inst.foodMan.foodMaxLv).Build();
                //GameManager.Inst.dataMan.Save(data);

                GameManager.Inst.dataMan.SaveUpdatedData(builder =>
                {
                    builder.SetFoodMaxLv(GameManager.Inst.foodMan.foodMaxLv);
                });

                AfterEnhance();
                Invoke("TriggerDisable", 0.5f);
            }


        }
        popupRaycaster.enabled = false;

    }

    private void PayGold()
    {
        GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.foodMaxCost.dataArray[GameManager.Inst.foodMan.foodMaxLv].price;

        //SaveData data = new DataBuilder().SetGold(GameManager.Inst.goldMan.Gold).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetGold(GameManager.Inst.goldMan.Gold);
        });
    }

    private void AfterEnhance()
    {

        SetFoodMaxText();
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
        upgrMenu.UpdateFoodMaxText();
        upgrMenu.ManageAllBtn();


        this.gameObject.SetActive(false);
    }
}
