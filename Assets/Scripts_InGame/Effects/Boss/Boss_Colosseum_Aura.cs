using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Colosseum_Aura : MonoBehaviour
{
    public int damage;
    public GameObject hitEffect;

    private Vector3 targetPos;


    public AudioClip skillSound;
    public AudioClip hitSound;

    private void OnEnable()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
        targetPos = transform.position + new Vector3(-5.0f, 0,0);
        
    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, targetPos, Time.deltaTime *4);

        if (transform.position == targetPos)
            Destroy(gameObject);

    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;
        if(atkTarget.layer.Equals(LayerMask.NameToLayer("Ally")))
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
            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.BossSkill, hitSound);

        }
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(-20.0f,0, 0));
    }
}
