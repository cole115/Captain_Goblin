using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Normal_Explosion : MonoBehaviour
{
    public int damage;
    public GameObject hitEffect;
    public AudioClip bombSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(bombSound);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;

        if(atkTarget.layer.Equals(LayerMask.NameToLayer("Enemy")))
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
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(damage);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.PlayerSkill, hitSound);
        }
    }
}
