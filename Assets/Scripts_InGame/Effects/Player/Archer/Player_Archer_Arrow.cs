using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Archer_Arrow : MonoBehaviour
{

    private float horizontalSpeed = 15.0f;
    private float verticalSpeed = 3.0f;
    private float targetDistance = 14f;
    private float gravity = 8f;


    private Vector2 initPosition;
    private float timeElapsed = 0f;


    private bool isHit = false;

    public int damage;
    public int critical;

    Transform arrowImageTransform;
    public GameObject hitEffect;
    public GameObject criticalEffect;
    public AudioClip attackSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        isHit = false;

        arrowImageTransform = transform.GetChild(0).GetComponent<Transform>();

        initPosition = transform.position;


        GameManager.Inst.audioMan.PlayImportantSfx(attackSound);
    }



    private void Update()
    {
        timeElapsed += Time.deltaTime;

        HorizontalMove();
        MoveArrowImage();

        if (transform.position.x > initPosition.x + targetDistance)
            Destroy(gameObject);
    }
    
    private void HorizontalMove()
    {
        transform.position += horizontalSpeed * Time.deltaTime * Vector3.right;
    }

    private void MoveArrowImage()
    {
        float y = verticalSpeed * timeElapsed - 0.5f * gravity * timeElapsed * timeElapsed;

        arrowImageTransform.localPosition = new Vector3(0, y, 0);


        float dy = verticalSpeed - gravity * timeElapsed;
        float dx = horizontalSpeed;
        float angle = Mathf.Atan2(dy,dx) * Mathf.Rad2Deg;

        arrowImageTransform.rotation = Quaternion.Euler(0,0,angle);
    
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

            GameManager.Inst.audioMan.PlayImportantSfx(hitSound);

            Destroy(gameObject);
        }

    }
}
