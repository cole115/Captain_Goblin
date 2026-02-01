using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Archer_Pierce : MonoBehaviour
{
    private float speed = 12.0f;

    public int damage;
    public int critical;

    private Vector3 targetPos;

    public GameObject hitEffect;
    public GameObject criticalEffect;
    public AudioClip skillSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
        targetPos = transform.position + new Vector3(14.0f,0,0);    
    }


    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPos, Time.deltaTime * speed);

        if (transform.position == targetPos)
            Destroy(gameObject);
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
        GameObject atkTarget = collision.gameObject;

        if (atkTarget.layer == LayerMask.NameToLayer("Enemy"))
        {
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

            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.PlayerSkill, hitSound);
        }

    }
}
