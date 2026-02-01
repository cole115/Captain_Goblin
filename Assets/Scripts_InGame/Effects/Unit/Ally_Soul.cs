using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ally_Soul : MonoBehaviour
{
    public AnimationClip curseClip;
    SpriteRenderer soulSprite;
    BoxCollider2D soulCollider;

    Ally_Curse curseScript;

    private float speed = 8.0f;
    private bool isHit = false;
    private float curseAnimTime;

    public int damage;

    public AudioClip attackSound;

    private void OnEnable()
    {
        soulSprite = GetComponent <SpriteRenderer>();
        soulCollider = GetComponent <BoxCollider2D>();
        isHit = false;

        curseScript = transform.GetChild(0).GetComponent<Ally_Curse>();
        curseScript.damage = damage;

        curseAnimTime = curseClip.length;

        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Magic, attackSound);
    }


    private void Update()
    {
        if(!isHit)
            transform.position += Vector3.right * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;

        if (atkTarget.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
            isHit = true;
            soulSprite.enabled = false;
            soulCollider.enabled = false;

            curseScript.gameObject.SetActive(true);

            Destroy(gameObject, curseAnimTime);
        }


    }
}
