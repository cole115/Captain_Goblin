using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Normal_Dagger : MonoBehaviour
{
    private float speed = 9.0f;
    private bool isHit = false;

    public int damage;

    public GameObject hitEffect;
    public AudioClip throwAudio;
    public AudioClip hitAudio;

    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(throwAudio);
    }


    private void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit) return;

        GameObject atkTarget = collision.gameObject;

        if(atkTarget.layer == LayerMask.NameToLayer("Enemy"))
        {
            isHit = true;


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
                Instantiate(hitEffect, collision.transform.position  +new Vector3(0, 0.6f, 0)+ ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayImportantSfx(hitAudio);

            Destroy(gameObject);
        }

    }
}
