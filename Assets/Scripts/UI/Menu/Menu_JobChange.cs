using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Menu_JobChange : MonoBehaviour
{
    private GraphicRaycaster popupRaycaster;
    public Menu_Upgrade upgrMenu;
    public Animator popupAnim;
    bool isUpgrDone = false;
    public AudioClip clickSound;
    public AudioClip lvUpSound;

    private void OnEnable()
    {
        popupRaycaster = transform.parent.GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;

        isUpgrDone = false;
        upgrMenu.DisableAllBtn();
    }


    public void ChangeToWarrior()
    {
        if(isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);

            GameManager.Inst.upgradeMan.currentJob = Job.Warrior;
            GameManager.Inst.upgradeMan.LevelUp();
            GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.lvCost.dataArray[9].price;

            //SaveData data = new DataBuilder().
            //    SetJob(Job.Warrior).
            //    SetPlayerLv(GameManager.Inst.upgradeMan.playerLv).
            //    SetGold(GameManager.Inst.goldMan.Gold).
            //    Build();

            //GameManager.Inst.dataMan.Save(data);

            GameManager.Inst.dataMan.SaveUpdatedData(builder =>
            {
                builder.SetJob(Job.Warrior)
                        .SetPlayerLv(GameManager.Inst.upgradeMan.playerLv)
                        .SetGold(GameManager.Inst.goldMan.Gold);

            });

            Debug.Log($"{GameManager.Inst.upgradeMan.currentJob} 전직!");

            isUpgrDone = true;
            upgrMenu.isUpgrading = false;
            upgrMenu.UpdateLvText();
            popupAnim.SetTrigger("Disable");
            Invoke("DisablePopup", 0.5f);
        }
        popupRaycaster.enabled = false;
    }

    public void ChnageToArcher()
    {
        if(isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);

            GameManager.Inst.upgradeMan.currentJob = Job.Archer;
            GameManager.Inst.upgradeMan.LevelUp();
            GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.lvCost.dataArray[9].price;

            //SaveData data = new DataBuilder().
            //    SetJob(Job.Archer).
            //    SetPlayerLv(GameManager.Inst.upgradeMan.playerLv).
            //    SetGold(GameManager.Inst.goldMan.Gold).
            //    Build();

            //GameManager.Inst.dataMan.Save(data);

            GameManager.Inst.dataMan.SaveUpdatedData(builder =>
            {
                builder.SetJob(Job.Archer)
                        .SetPlayerLv(GameManager.Inst.upgradeMan.playerLv)
                        .SetGold(GameManager.Inst.goldMan.Gold);

            });

            Debug.Log($"{GameManager.Inst.upgradeMan.currentJob} 전직!");

            isUpgrDone = true;
            upgrMenu.isUpgrading = false;
            upgrMenu.UpdateLvText();
            popupAnim.SetTrigger("Disable");
            Invoke("DisablePopup", 0.5f);
        }
        popupRaycaster.enabled = false;
    }

    public void ChangeToMagician()
    {
        if (isUpgrDone == false)
        {
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);

            GameManager.Inst.upgradeMan.currentJob = Job.Magician;
            GameManager.Inst.upgradeMan.LevelUp();
            GameManager.Inst.goldMan.Gold -= GameManager.Inst.goldMan.lvCost.dataArray[9].price;


            //SaveData data = new DataBuilder().
            //    SetJob(Job.Magician).
            //    SetPlayerLv(GameManager.Inst.upgradeMan.playerLv).
            //    SetGold(GameManager.Inst.goldMan.Gold).
            //    Build();

            //GameManager.Inst.dataMan.Save(data);

            GameManager.Inst.dataMan.SaveUpdatedData(builder =>
            {
                builder.SetJob(Job.Magician)
                        .SetPlayerLv(GameManager.Inst.upgradeMan.playerLv)
                        .SetGold(GameManager.Inst.goldMan.Gold);
                
            });

            Debug.Log($"{GameManager.Inst.upgradeMan.currentJob} 전직!");

            isUpgrDone = true;
            upgrMenu.isUpgrading = false;
            upgrMenu.UpdateLvText();
            popupAnim.SetTrigger("Disable");
            Invoke("DisablePopup", 0.5f);
        }
        popupRaycaster.enabled = false;
    }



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
