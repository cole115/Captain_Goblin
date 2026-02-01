using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UnitGoldText : MonoBehaviour
{
    TextMeshProUGUI goldText;
    public InGameGold inGameGold;

    private void Awake()
    {
        goldText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        ShowGold();
    }

    private void ShowGold()
    {
        int currGold = inGameGold.unitGoldSum;

        if(currGold>0 && currGold< 100000)
        {
            goldText.text = string.Format("{0:#,###}", currGold) + "G";
        }
        else if(currGold == 0)
        {
            goldText.text = "0G";
        }

    }
}
