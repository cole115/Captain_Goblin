using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StaminaBar_Archer : MonoBehaviour
{
    Player_Archer player;

    public float targetStam;
    public float stamGuage;
    private float smoothSpeed = 8f;


    public Image stamFill;

    

    public void OnEnable()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<Player_Archer>();
        if (player == null)
            Debug.LogError("스태미나 바가 Player를 찾지 못함");

        stamGuage = player.maxStam;

    }

    private void Update()
    {
        targetStam = player.currStam;


        stamGuage = Mathf.Lerp(stamGuage, targetStam, Time.deltaTime * smoothSpeed);
        stamFill.fillAmount = stamGuage / player.maxStam;
    }


}
