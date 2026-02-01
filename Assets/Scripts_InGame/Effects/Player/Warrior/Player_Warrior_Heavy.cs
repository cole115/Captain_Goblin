using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Warrior_Heavy : MonoBehaviour
{
    private bool isHit = false;

    public int damage;


    public bool isBossDead;
    public bool isProcessed;

    public GameObject hitEffect;


    private Animator anim;
    private float animLength;

    public AudioClip skillSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        isBossDead = false;
        isProcessed = false;
        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
        anim = GetComponent<Animator>();
        animLength = anim.GetCurrentAnimatorStateInfo(0).length;

        StartCoroutine(DestroyEffect());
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
                    baseScript.TakeDamage(damage);
                    if (baseScript.health <= 0)
                        isBossDead = true;
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(-6.0f, 2.5f, 0) + ((Vector3)Random.insideUnitCircle), Quaternion.identity);

            }
            else if (atkTarget.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    bossScript.TakeDamage(damage);
                    if (bossScript.Health <= 0)
                        isBossDead = true;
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
                Instantiate(hitEffect, collision.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayImportantSfx(hitSound);

        }
        
    }


    IEnumerator DestroyEffect()
    {
        yield return new WaitForSeconds(animLength);
        isProcessed = true;
        Destroy(gameObject);
    }

}
