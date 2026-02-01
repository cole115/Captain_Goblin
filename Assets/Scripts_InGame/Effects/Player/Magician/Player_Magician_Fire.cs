using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Magician_Fire : MonoBehaviour
{
    public AnimationClip nukeClip;
    SpriteRenderer fireSprite;
    BoxCollider2D fireCollider;

    Player_Magician_Nuke nukeScript;

    public AudioClip skillSound;

    private float speed = 8.0f;

    public int damage;  

    private float nukeAnimTime;

    private bool isHit;

    private void OnEnable()
    {
        fireSprite = GetComponent<SpriteRenderer>();
        fireCollider = GetComponent<BoxCollider2D>();

        isHit = false;

        nukeScript = transform.GetChild(0).GetComponent<Player_Magician_Nuke>();
        nukeScript.damage = damage;

        nukeAnimTime = nukeClip.length;

        GameManager.Inst.audioMan.PlayImportantSfx(skillSound);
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
        GameObject atkTarget = collision.gameObject;

        if (atkTarget.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
            isHit = true;
            fireSprite.enabled = false;
            fireCollider.enabled = false;

            nukeScript.gameObject.SetActive(true);

            Destroy(gameObject, nukeAnimTime);
        }


    }
}
