using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBar : MonoBehaviour
{
    Image hpImage; 

    int currHp;
    int maxHp;

    bool isDamaged;


    private void Awake()
    {
        hpImage = transform.GetChild(1).GetComponent<Image>();
    }

    

    public void InitializeHp(int max)
    {
        maxHp = max;
        currHp = max;
        hpImage.fillAmount = 1;

    }


    public IEnumerator DamageHpBar(int damage)
    {
        hpImage.color = new Color(hpImage.color.r, hpImage.color.g, hpImage.color.b, 0.2f);
        GetDamage(damage);
        yield return new WaitForSeconds(0.1f);
        hpImage.color = new Color(hpImage.color.r, hpImage.color.g, hpImage.color.b, 1f);
    }

    public void HealHp(int heal)
    {
        currHp += heal;
        if(currHp >= maxHp) { currHp = maxHp; }
        Debug.Log($"체력 바 최대 체력 : {maxHp} 현재 체력 : {currHp} 힐 : {heal}");
        hpImage.fillAmount = (float)currHp / maxHp * 0.75f + 0.25f;
    }




    private void GetDamage(int damage)
    {
        currHp -= damage;
        if(currHp < 0) { currHp = 0; }


        Debug.Log($"체력 바 최대 체력 : {maxHp} 현재 체력 : {currHp} 데미지 : {damage}");

        hpImage.fillAmount = (float)currHp / maxHp * 0.75f + 0.25f;
    }
}
