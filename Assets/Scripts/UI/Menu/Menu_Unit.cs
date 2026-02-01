using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Unit : MonoBehaviour
{
    // 유닛 그리드 버튼창
    [SerializeField]
    GameObject unitGrid;
    Button[] unitButtons;
    AllyUnitData[] units;
    int selUnit;
    int currLv;


    Menu_Unit_Cost unitCost;
    UnitManager unitMan;


    // 유닛 스테이터스 텍스트
    [SerializeField]
    GameObject unitDetail;
    public Button lvUpBtn;
    private Dictionary<string, TextMeshProUGUI> statusText = new Dictionary<string, TextMeshProUGUI>();
    TextMeshProUGUI[] textObject;

    // 레벨업 버튼 텍스트
    public TextMeshProUGUI lvUpBtnText;

    public AudioClip clickSound;
    public AudioClip lvUpSound;

    [Header("Images")]
    public Sprite[] unitImages = new Sprite[9];
    public Image imageBox;

    private void Start()
    {
        unitCost = GetComponent<Menu_Unit_Cost>();
        unitMan = GameManager.Inst.unitMan;

        unitButtons = unitGrid.GetComponentsInChildren<Button>();
        units = unitMan.unitDatas;

        textObject = unitDetail.GetComponentsInChildren<TextMeshProUGUI>();
        lvUpBtn.onClick.AddListener(LvUpUnit);

        AttachUnitGrid();
        AttachUnitDetail();
        LockUnits();

        Initialize();
    }

    private void Initialize()
    {
        selUnit = -1;
        lvUpBtn.enabled = false;
        imageBox.enabled = false;
    }

    private void AttachUnitGrid()
    {
        for (int i = 0; i < units.Length; i++)
        {
            int temp = i;
            unitButtons[i].onClick.AddListener(() => ChangeUnit(temp));
        }
    }

    private void AttachUnitDetail()
    {
        foreach (TextMeshProUGUI textComponent in textObject)
        {
            if (textComponent.name.StartsWith("Stat_"))
            {
                statusText[textComponent.name] = textComponent;
            }
        }
    }

    private void LockUnits()
    {
        Button[] unitGridBtns = transform.GetChild(0).GetComponentsInChildren<Button>();
        Color lockColor = new(0.5f, 0.5f, 0.5f);
        int unlockNum = GameManager.Inst.unitMan.UnitUnlock;


        for (int i = 0; i < unitGridBtns.Length; i++)
        {
            GameObject btnObject = unitGridBtns[i].gameObject;
            Image unitImage = btnObject.transform.GetChild(0).GetComponent<Image>();
            GameObject lockImage = btnObject.transform.GetChild(1).gameObject;

            if (i <= unlockNum - 1)
            {
                unitGridBtns[i].enabled = true;
                unitImage.color = Color.white;
                lockImage.SetActive(false);
            }
            else
            {
                unitGridBtns[i].enabled = false;
                unitImage.color = lockColor;
                lockImage.SetActive(true);
            }

        }
    }

    private void ChangeUnit(int index)
    {
        if (!lvUpBtn.enabled)
            lvUpBtn.enabled = true;
        if (!imageBox.enabled)
            imageBox.enabled = true;


        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        selUnit = index;
        //Debug.Log(selUnit);

        if (selUnit == 8) 
            imageBox.rectTransform.localScale = new Vector3(1.2f, 1, 1);
        else             
            imageBox.rectTransform.localScale = new Vector3(1, 1, 1);


        imageBox.sprite = unitImages[selUnit];
        
        RefreshStat();
    }


    
    private void LvUpUnit()
    {
        

        if(GameManager.Inst.goldMan.Gold >= unitCost.ReturnPrice(selUnit, currLv))
        {
            GameManager.Inst.goldMan.Gold -= unitCost.ReturnPrice(selUnit, currLv);
            GameManager.Inst.audioMan.PlayImportantSfx(lvUpSound);
            if (unitMan.unitLv[selUnit] < 10)
            {
                unitMan.unitLv[selUnit] += 1;
            }
            unitMan.newHp(selUnit);
            unitMan.newAtk(selUnit);
            RefreshStat();
        }
        SaveLvUp();
    }

    private void RefreshStat()
    {
        currLv = unitMan.unitLv[selUnit];
        UpdateStatText();
        ChangeLvUpBtn();
    }



    private void UpdateStatText()
    {
        statusText["Stat_UnitName"].text = unitMan.ReturnName(selUnit);
        statusText["Stat_CurrLv"].text = "Current Level : " + unitMan.unitLv[selUnit].ToString();
        statusText["Stat_Hp_Prev"].text = string.Format("{0:#,###}", unitMan.ally_hp[selUnit]);
        statusText["Stat_Atk_Prev"].text = string.Format("{0:#,###}", unitMan.ally_atk[selUnit]);
        statusText["Stat_Spd"].text = string.Format("{0:#,###}", unitMan.ally_spd[selUnit]);
        if (unitMan.unitLv[selUnit] < 10)
        {
            if (unitMan.unitLv[selUnit] < 9)
            {
                statusText["Stat_Hp_New"].text = string.Format("{0:#,###}", unitMan.ally_hp[selUnit] + unitMan.unitDatas[selUnit].inc_Hp);
                statusText["Stat_Atk_New"].text = string.Format("{0:#,###}", unitMan.ally_atk[selUnit] + unitMan.unitDatas[selUnit].inc_Atk);
            }
            else
            {
                statusText["Stat_Hp_New"].text = string.Format("{0:#,###}", unitMan.ally_hp[selUnit] + unitMan.unitDatas[selUnit].inc_Hp * 2);
                statusText["Stat_Atk_New"].text = string.Format("{0:#,###}", unitMan.ally_atk[selUnit] + unitMan.unitDatas[selUnit].inc_Atk * 2);
            }    
        }
        else
        {
            statusText["Stat_Hp_New"].text = "---";
            statusText["Stat_Atk_New"].text = "---";
        }
    }




    private void ChangeLvUpBtn()
    {
        if (unitMan.unitLv[selUnit] < 10)
        {
            lvUpBtnText.text = string.Format("{0:#,###}",unitCost.ReturnPrice(selUnit, currLv)) + "G";
            lvUpBtn.interactable = true;

            if (GameManager.Inst.goldMan.Gold < unitCost.ReturnPrice(selUnit, currLv))
            {
                lvUpBtn.interactable = false;
            }


        }            
        else if (unitMan.unitLv[selUnit] == 10)
        {
            lvUpBtnText.text = "Max Level!!";
            lvUpBtn.interactable = false;
        }
            
    }



    private void SaveLvUp()
    {

        //SaveData data = new DataBuilder().SetUnitLv(unitMan.unitLv.ToArray()).SetGold(GameManager.Inst.goldMan.Gold).Build();
        //GameManager.Inst.dataMan.Save(data);

        GameManager.Inst.dataMan.SaveUpdatedData(builder =>
        {
            builder.SetUnitLv(unitMan.unitLv.ToArray())
                    .SetGold(GameManager.Inst.goldMan.Gold);
        });
    }


    

    
}


