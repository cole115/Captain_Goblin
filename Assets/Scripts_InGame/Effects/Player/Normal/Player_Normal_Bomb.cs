using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Player_Normal_Bomb : MonoBehaviour
{

    public AnimationClip explosionClip;
    public AudioSource bombTicking;
    SpriteRenderer bombSprite;
    BoxCollider2D bombCollider;

    Player_Normal_Explosion explosionScript;

    

    private float speed = 6.0f;

    public int damage; 

    private float explodeAnimTime;

    private bool isHit;

    private void OnEnable()
    {
        bombSprite = GetComponent<SpriteRenderer>();
        bombCollider = GetComponent<BoxCollider2D>();
        


        isHit = false;

        explosionScript = transform.GetChild(0).GetComponent<Player_Normal_Explosion>();
        explosionScript.damage = damage;

        explodeAnimTime = explosionClip.length;

        bombTicking.Play();
    }


    private void Update()
    {
        if(!isHit)
        {
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameObject atkTarget = collision.gameObject;

        if(atkTarget.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
            isHit = true;
            bombSprite.enabled = false;
            bombCollider.enabled = false;
            if (bombTicking.isPlaying)
                bombTicking.Stop();

            explosionScript.gameObject.SetActive(true);

            Destroy(gameObject, explodeAnimTime);
        }



    }




}
