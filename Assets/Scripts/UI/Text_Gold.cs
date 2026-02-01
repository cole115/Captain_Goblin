using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Text_Gold : MonoBehaviour
{
    TextMeshProUGUI goldText;
    int gold;

    private void Start()
    {
        goldText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        gold = GameManager.Inst.goldMan.Gold;
        

        if(gold>0 && gold < 1000000)
            goldText.text = "GOLD : " + string.Format("{0:#,###}",gold) + "G";
        else if (gold ==0)
            goldText.text = "GOLD : 0G";
    }


}
