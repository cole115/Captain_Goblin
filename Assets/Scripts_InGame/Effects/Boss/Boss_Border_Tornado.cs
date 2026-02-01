using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Border_Tornado : MonoBehaviour
{
    public int damage;

    private float speed = 5.0f;

    public GameObject hitEffect;
    public GameObject abyssEffect;

    public AudioClip skillSound;
    public AudioClip hitSound;

    
    private float abyssCool;
    private float abyssCoolLength = 0.4f;
    private int abyssProbability = 70;


    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
    }

    private void Update()
    {
        transform.position -= Vector3.right * speed * Time.deltaTime;

        if(abyssCool >0)
        {
            abyssCool -= Time.deltaTime;
        }    

    }
    



    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;
        if (atkTarget.layer.Equals(LayerMask.NameToLayer("Ally")))
        {
            if (atkTarget.CompareTag("Player"))
            {
                Job playerJob = GameManager.Inst.upgradeMan.currentJob;
                switch (playerJob)
                {
                    case Job.Normal:
                        Player_Normal normScript = atkTarget.GetComponentInChildren<Player_Normal>();
                        if (normScript != null) { normScript.TakeDamage(damage); }
                        break;
                    case Job.Warrior:
                        Player_Warrior warrScript = atkTarget.GetComponentInChildren<Player_Warrior>();
                        if (warrScript != null) { warrScript.TakeDamage(damage); }
                        break;
                    case Job.Archer:
                        Player_Archer archScript = atkTarget.GetComponentInChildren<Player_Archer>();
                        if (archScript != null) { archScript.TakeDamage(damage); }
                        break;
                    case Job.Magician:
                        Player_Magician magiScript = atkTarget.GetComponentInChildren<Player_Magician>();
                        if (magiScript != null) { magiScript.TakeDamage(damage); }
                        break;

                }


            }
            else if (atkTarget.CompareTag("Ally"))
            {
                AllyStat allyScript = atkTarget.GetComponent<AllyStat>();
                if (allyScript != null)
                {
                    allyScript.TakeDamage(damage);
                }
            }

            Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.Euler(0, 180, 0));
            GameManager.Inst.audioMan.PlayImportantSfx(hitSound);

            RandomCreateAbyss();

        }

    }


    private void RandomCreateAbyss()
    {
        if (abyssCool > 0) return;
        int randomValue = Random.Range(0, 100);
        bool abyss = randomValue < abyssProbability;
        if(abyss)
        {
            abyssEffect.GetComponent<Boss_Border_Abyss>().damage = (int)(damage * 0.3f);
            Instantiate(abyssEffect, transform.position + RandomY(), Quaternion.identity);
            abyssCool = abyssCoolLength;
        }


    }


    private Vector3 RandomY()
    {
        float randomY = 1.4f;
        Vector3 randomPos = new Vector3(-1.6f, Random.Range(-randomY, randomY) - 0.4f,0);
        return randomPos;   
     }   

}


