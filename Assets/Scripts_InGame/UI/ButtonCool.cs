using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonCool : MonoBehaviour
{
    Button button;
    public Image[] top;    

    float cooltimeCounter;
    public float cooltimeLength;
    bool isCooling;

    [HideInInspector] 
    public Player_Archer archerPlayer;
    public int staminaCost;

    private void Awake()
    {
        button = GetComponent<Button>();
        top = transform.GetChild(1).GetComponentsInChildren<Image>();

        isCooling = false;
    }



    private void Update()
    {
        if(cooltimeCounter > 0)
        {
            isCooling = true;
            cooltimeCounter -= Time.deltaTime;
        }          
        else
        {
            isCooling = false;
            cooltimeCounter = 0;
        }
            

        CoolingButton();

    }

    public void SetCool(float cool)
    {
        if(!isCooling)
        {
            cooltimeLength = cool;
            cooltimeCounter = cool;
        }
        
    }

    public void CoolingButton()
    {
        if(cooltimeCounter >0 )
        {
            
            top[0].fillAmount = cooltimeCounter / cooltimeLength;
            top[1].fillAmount = cooltimeCounter / cooltimeLength;
            button.interactable = false;
        }    
        else if(archerPlayer != null && archerPlayer.currStam < staminaCost)
        {
            top[0].fillAmount = 0;
            top[1].fillAmount = 0;
            button.interactable = false;
        }
        else
        {
            top[0].fillAmount = 1;
            top[1].fillAmount = 1;
            button.interactable = true;
        }
    }


    
}
