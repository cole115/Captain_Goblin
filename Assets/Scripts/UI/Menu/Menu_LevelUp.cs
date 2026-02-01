using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_LevelUp : MonoBehaviour
{
    private GraphicRaycaster popupRaycaster;
    public Menu_Upgrade upgrMenu;

    public GameObject[] playerImage;
    public Animator popupAnim;
    Animator playerAnim;
   
    
    private Dictionary<string, TextMeshProUGUI> statusText = new();
    TextMeshProUGUI[] textObject;

    public TextMeshProUGUI jobStatHead;
    public Animator[] addStatAnim;

    [Header("Audio")]
    public AudioClip clickSound;
    public AudioClip lvUpSound;

    NormStat normStat;
    WarrStat warrStat;
    ArchStat archStat;
    MagiStat magiStat;

    public int currLv;
    bool isUpgrDone;

    private void OnEnable()
    {
        popupRaycaster = transform.parent.GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;

        isUpgrDone = false;
        upgrMenu.DisableAllBtn();
        for (int i=0; i< addStatAnim.Length; i++)
        {
            addStatAnim[i].Rebind();
        }
        
        



        for(int i = 0; i < playerImage.Length; i++)
        {
            playerImage[i].SetActive(false);
        
        }


        textObject = GetComponentsInChildren<TextMeshProUGUI>();

        normStat = GameManager.Inst.upgradeMan.normStat;
        warrStat = GameManager.Inst.upgradeMan.warrStat;
        archStat = GameManager.Inst.upgradeMan.archStat;
        magiStat = GameManager.Inst.upgradeMan.magiStat;

        currLv = GameManager.Inst.upgradeMan.playerLv;
        Debug.Log($"레벨업전 현재 레벨은 {currLv}");

        AttachText();


        Initialize();
    }




    private void AttachText()
    {
        foreach(TextMeshProUGUI textComponent in textObject)
        {
            if(textComponent.name.StartsWith("Stat_"))
            {
                statusText[textComponent.name] = textComponent;
            }
        }
    }

    // 강화전 스테이터스를 표시
    private void Initialize()
    {
        ChangeJob();
        UpdateStatText();
        PlusStatText();
    }

    private void ChangeJob()
    {
        Job job = GameManager.Inst.upgradeMan.currentJob;

        switch (job)
        {
            case (Job.Normal):
                playerImage[0].SetActive(true);
                playerAnim = playerImage[0].GetComponentInChildren<Animator>();
                break;
            case (Job.Warrior):
                playerImage[1].SetActive(true);
                playerAnim = playerImage[1].GetComponentInChildren<Animator>();
                break;
            case (Job.Archer):
                playerImage[2].SetActive(true);
                playerAnim = playerImage[2].GetComponentInChildren<Animator>();
                break;
            case (Job.Magician):
                playerImage[3].SetActive(true);
                playerAnim = playerImage[3].GetComponentInChildren<Animator>();
                break;

        }
    }


    private void UpdateStatText()
    {
        switch (GameManager.Inst.upgradeMan.currentJob)
        {
            case (Job.Normal):
                jobStatHead.text = "";
                statusText["Stat_CurrHp"].text = string.Format("{0:#,###}", normStat.health);
                statusText["Stat_CurrAtk"].text = string.Format("{0:#,###}", normStat.attack);
                statusText["Stat_CurrJobStat"].text = "";
                break;
            case (Job.Warrior):
                jobStatHead.text = "흡혈 강화";
                statusText["Stat_CurrHp"].text = string.Format("{0:#,###}", warrStat.health);
                statusText["Stat_CurrAtk"].text = string.Format("{0:#,###}", warrStat.attack);
                statusText["Stat_CurrJobStat"].text = string.Format("{0:#,###}", warrStat.lifeSteal) + "%";
                break;
            case (Job.Archer):
                jobStatHead.text = "치명타 확률 강화";
                statusText["Stat_CurrHp"].text = string.Format("{0:#,###}", archStat.health);
                statusText["Stat_CurrAtk"].text = string.Format("{0:#,###}", archStat.attack);
                statusText["Stat_CurrJobStat"].text = string.Format("{0:#,###}", archStat.critical) + "%";
                break;
            case (Job.Magician):
                jobStatHead.text = "쿨타임 감소 강화";
                statusText["Stat_CurrHp"].text = string.Format("{0:#,###}", magiStat.health);
                statusText["Stat_CurrAtk"].text = string.Format("{0:#,###}", magiStat.attack);
                statusText["Stat_CurrJobStat"].text = string.Format("{0:#,###}", magiStat.skill_coolReduction) + "%";
                break;
        }



    }

    private void PlusStatText()
    {

        switch (GameManager.Inst.upgradeMan.currentJob)
        {
            case (Job.Normal):
                statusText["Stat_AddHp"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.norm.dataArray[currLv].health - normStat.health);
                statusText["Stat_AddAtk"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.norm.dataArray[currLv].attack - normStat.attack);
                statusText["Stat_AddJobStat"].text = "";
                break;
            case (Job.Warrior):
                statusText["Stat_AddHp"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.warr.dataArray[currLv - 9].health - warrStat.health);
                statusText["Stat_AddAtk"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.warr.dataArray[currLv - 9].attack - warrStat.attack);
                statusText["Stat_AddJobStat"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.warr.dataArray[currLv - 9].lifeSteal - warrStat.lifeSteal);
                break;
            case (Job.Archer):
                statusText["Stat_AddHp"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.arch.dataArray[currLv - 9].health - archStat.health);
                statusText["Stat_AddAtk"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.arch.dataArray[currLv - 9].attack - archStat.attack);
                statusText["Stat_AddJobStat"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.arch.dataArray[currLv - 9].critical - archStat.critical);
                break;
            case (Job.Magician):
                statusText["Stat_AddHp"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.magi.dataArray[currLv - 9].health - magiStat.health);
                statusText["Stat_AddAtk"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.magi.dataArray[currLv - 9].attack - magiStat.attack);
                statusText["Stat_AddJobStat"].text = "+" + string.Format("{0:#,###}", GameManager.Inst.upgradeMan.magi.dataArray[currLv - 9].skill_coolReduction - magiStat.skill_coolReduction);
                break;
        }
    }








    // 강화 후 스테이터스를 표시. 버튼에 등록
    public void LevelUp()
    {
        if (isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);
            GameManager.Inst.upgradeMan.LevelUp();

            PayGold();
            AfterEnhance();

            //SaveData data = new DataBuilder().SetPlayerLv(GameManager.Inst.upgradeMan.playerLv).Build();
            //GameManager.Inst.dataMan.Save(data);
            GameManager.Inst.dataMan.SaveUpdatedData(builder =>
            {
                builder.SetPlayerLv(GameManager.Inst.upgradeMan.playerLv);
            });


            Invoke("TriggerDisable", 0.5f);
        }

        popupRaycaster.enabled = false;
    }

    private void PayGold()
    {
        GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.lvCost.dataArray[currLv].price;

        //SaveData data = new DataBuilder().SetGold(GameManager.Inst.goldMan.Gold).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetGold(GameManager.Inst.goldMan.Gold);
        });
    }




    private void AfterEnhance()
    {
        playerAnim.SetTrigger("7_Skill_1");
        UpdateStatText();
        for(int i=0; i<addStatAnim.Length; i++) 
        {
            addStatAnim[i].SetTrigger("Play");
        }
        isUpgrDone = true;

    }    





    // 취소. 버튼에 등록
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
        upgrMenu.UpdateLvText();
        upgrMenu.ManageAllBtn();
        this.gameObject.SetActive(false);
    }



}
