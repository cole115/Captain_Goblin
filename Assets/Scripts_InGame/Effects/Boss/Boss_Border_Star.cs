using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Border_Star : MonoBehaviour
{
    SpriteRenderer starSprite;
    BoxCollider2D starCollider;

    GameObject flashEffect;
    public GameObject hitEffect;

    public int damage;

    private float speed = 9.0f;
    private float flashAnimTime;
    private bool isHit;

    public AnimationClip flashClip;
    public AudioClip attackSound;
    public AudioClip hitSound;
    public AudioClip flashSound;

    private void OnEnable()
    {
        starSprite = GetComponent<SpriteRenderer>();
        starCollider = GetComponent<BoxCollider2D>();
        flashEffect = transform.GetChild(0).gameObject;
        flashEffect.SetActive(false);

        isHit = false;

        flashAnimTime = flashClip.length;

        GameManager.Inst.audioMan.PlayImportantSfx(attackSound);

    }

    private void Update()
    {
        if(!isHit)
        {
            transform.position -= Vector3.right * speed *Time.deltaTime;
        }    
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isHit) return;
        GameObject atkTarget = collision.gameObject;
        if (atkTarget.layer.Equals(LayerMask.NameToLayer("Ally")))
        {
            isHit = true;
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

            CreateFlash();
        }
    }

    private void CreateFlash()
    {
        starSprite.enabled = false;
        starCollider.enabled = false;

        flashEffect.SetActive(true);
        GameManager.Inst.audioMan.PlayImportantSfx(flashSound);

        Destroy(gameObject, flashAnimTime);
    }
}
