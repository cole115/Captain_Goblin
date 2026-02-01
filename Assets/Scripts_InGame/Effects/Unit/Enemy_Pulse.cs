using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Pulse : MonoBehaviour
{
    public AnimationClip voidClip;
    SpriteRenderer pulseSprite;
    BoxCollider2D pulseCollider;

    Enemy_Void voidScript;

    private float speed = 7.0f;
    private bool isHit = false;
    private float voidAnimTime;

    public int damage;

    public AudioClip attackSound;

    private void OnEnable()
    {
        pulseSprite = GetComponent<SpriteRenderer>();
        pulseCollider = GetComponent<BoxCollider2D>();

        isHit = false;

        voidScript = transform.GetChild(0).GetComponent<Enemy_Void>();
        voidScript.damage = damage;

        voidAnimTime = voidClip.length;

        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Magic, attackSound);
    }


    private void Update()
    {
        if(!isHit)
            transform.position -= Vector3.right * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;

        if (atkTarget.layer.Equals(LayerMask.NameToLayer("Ally")))
        {
            isHit = true;
            pulseSprite.enabled = false;
            pulseCollider.enabled = false;

            voidScript.gameObject.SetActive(true);

            Destroy(gameObject, voidAnimTime);
        }


    }
}
