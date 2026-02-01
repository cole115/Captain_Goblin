using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Player_Magician_Cold : MonoBehaviour
{
    SpriteRenderer coldSprite;
    BoxCollider2D coldCollider;

    GameObject freezeEffect;
    public GameObject hitEffect;

    public int damage;

    private float speed = 9.0f;    
    private float freezeAnimTime;
    private bool isHit;

    private float flipInterval = 0.1f;

    public AnimationClip freezeClip;
    public AudioClip attackSound;
    public AudioClip hitSound;
    public AudioClip freezeSound;


    private void OnEnable()
    {
        coldSprite = GetComponent<SpriteRenderer>();
        coldCollider = GetComponent<BoxCollider2D>();
        freezeEffect = transform.GetChild(0).gameObject;
        freezeEffect.SetActive(false);
        
        isHit = false;

        freezeAnimTime = freezeClip.length;

        StartCoroutine(RandomFlip());
        GameManager.Inst.audioMan.PlayImportantSfx(attackSound);

    }

    private void Update()
    {
        if (!isHit)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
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

            GameManager.Inst.audioMan.PlayImportantSfx(hitSound);


            CreateFreeze();
            
        }
    }

    IEnumerator RandomFlip()
    {
        while(true)
        {
            coldSprite.flipX = Random.value > 0.5f;
            coldSprite.flipY = Random.value > 0.5f;

            yield return new WaitForSeconds(flipInterval);
        }
    }


    private void CreateFreeze()
    {
        coldSprite.enabled = false;
        coldCollider.enabled = false;

        freezeEffect.SetActive(true);
        GameManager.Inst.audioMan.PlayImportantSfx(freezeSound);

        Destroy(gameObject, freezeAnimTime);

    }


}
