using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BossHpBar : MonoBehaviour
{
    Image bossHpImage;

    int currBossHp;
    int maxBossHp;


    private void OnEnable()
    {
        bossHpImage = transform.GetChild(1).GetComponent<Image>();
    }

    public void InitBossHp(int max)
    {
        maxBossHp = max;
        currBossHp = max;
        bossHpImage.fillAmount = 1;
            
    }

    public IEnumerator DamageBossHpBar(int damage)
    {
        bossHpImage.color = new Color(bossHpImage.color.r, bossHpImage.color.g, bossHpImage.color.b, 0.2f);
        GetDamage(damage);
        yield return new WaitForSeconds(0.1f);
        bossHpImage.color = new Color(bossHpImage.color.r, bossHpImage.color.g, bossHpImage.color.b, 1f);
    }

    private void GetDamage(int damage)
    {
        currBossHp -= damage;
        if (currBossHp < 0) { currBossHp = 0; }
        bossHpImage.fillAmount = (float)currBossHp / maxBossHp;
    }
}
