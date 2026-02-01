using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllyStat_Werewolf : AllyStat
{
    GameObject clawEffect;


    protected override void OnEnable()
    {
        base.OnEnable();
        clawEffect = transform.GetChild(0).gameObject;
        clawEffect.SetActive(false);
    }


    protected override void Attack()
    {
        base.Attack();
        StartCoroutine(ShowClaw());
    }


    IEnumerator ShowClaw()
    {
        clawEffect.SetActive(true);
        float clawTime = clawEffect.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(clawTime);
        clawEffect.SetActive(false);
    }


}
