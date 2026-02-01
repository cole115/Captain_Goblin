using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player_Magician_Lightning : MonoBehaviour
{
    public AnimationClip sparkClip;
    SpriteRenderer lightningSprite;
    BoxCollider2D lightningCollider;
    Player_Magician_Spark sparkScript;

    public int damage;
    private float speed = 8.0f;
    private bool isArrived = false;
    

    private Vector3 targetPos;

    public GameObject hitEffect;
    public AudioClip skillSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        isArrived = false;
        lightningSprite = GetComponent<SpriteRenderer>();
        lightningCollider = GetComponent<BoxCollider2D>();
        sparkScript = transform.GetChild(0).GetComponent<Player_Magician_Spark>();
        sparkScript.damage = damage;

        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
        targetPos = transform.position + new Vector3(6.0f, 0, 0);
    }


    private void Update()
    {
        if(!isArrived)
        transform.position = Vector2.MoveTowards(transform.position, targetPos, Time.deltaTime * speed);

        if (transform.position == targetPos)
        {
            isArrived = true;
            EnableSpark();
        }
            
    }

    private void EnableSpark()
    {
        lightningSprite.enabled = false;
        lightningCollider.enabled = false;

        sparkScript.gameObject.SetActive(true);

        Destroy(gameObject, sparkClip.length);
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
                    baseScript.TakeDamage(damage);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(-6.0f, 2.5f, 0) + ((Vector3)Random.insideUnitCircle), Quaternion.identity);
            }
            else if (atkTarget.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    bossScript.TakeDamage(damage);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            else if (atkTarget.CompareTag("Enemy"))
            {
                //Debug.Log("Attack Enemy");
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(damage);
                }
                Instantiate(hitEffect, collision.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.PlayerSkill, hitSound);
        }

    }
}
