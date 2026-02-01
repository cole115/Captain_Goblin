using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Archer_Charge : MonoBehaviour
{
    private float speed = 14.0f;
    private bool isHit = false;

    public int damage;
    public int critical;

    public GameObject hitEffect;
    public GameObject criticalEffect;
    public AudioClip skillSound;
    public AudioClip hitsound;

    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
    }


    private void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    private int CriticalHit()
    {
        int randomValue = Random.Range(0, 100);

        bool isCritical = randomValue < critical;
        int critDmg = isCritical ? damage * 2 : damage;

        if (isCritical)
        {
            hitEffect = criticalEffect;
            Debug.Log($"Critical Hit!!! Damage : {critDmg}");
        }
            
        return critDmg;

    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit) return;

        GameObject atkTarget = collision.gameObject;

        if (atkTarget.layer == LayerMask.NameToLayer("Enemy"))
        {
            isHit = true;


            if (atkTarget.CompareTag("Base"))
            {
                EnemyBase baseScript = atkTarget.GetComponent<EnemyBase>();
                if (baseScript != null)
                {
                    baseScript.TakeDamage(CriticalHit());
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(-6.0f, 2.5f, 0) + ((Vector3)Random.insideUnitCircle), Quaternion.identity);
            }
            else if (atkTarget.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    bossScript.TakeDamage(CriticalHit());
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            else if (atkTarget.CompareTag("Enemy"))
            {
                //Debug.Log("Attack Enemy");
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(CriticalHit());
                }
                Instantiate(hitEffect, collision.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayImportantSfx(hitsound);

            Destroy(gameObject);
        }

    }
}
