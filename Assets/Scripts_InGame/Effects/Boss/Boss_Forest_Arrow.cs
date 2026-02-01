using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Forest_Arrow : MonoBehaviour
{
    private float horizontalSpeed = 15.0f;
    private float verticalSpeed = 3.0f;
    private float targetDistance = 14f;
    private float gravity = 8f;

    private Vector2 initPosition;
    private float timeElapsed = 0f;

    private bool isHit = false;

    public int damage;

    Transform arrowImageTransform;
    public GameObject hitEffect;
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

        if (transform.position.x < initPosition.x - targetDistance)
            Destroy(gameObject);
    }

    private void HorizontalMove()
    {
        transform.position -= horizontalSpeed * Time.deltaTime * Vector3.right;
    }

    private void MoveArrowImage()
    {
        float y = verticalSpeed * timeElapsed - 0.5f * gravity * timeElapsed * timeElapsed;

        arrowImageTransform.localPosition = new Vector3(0, y, 0);


        float dy = verticalSpeed - gravity * timeElapsed;
        float dx = horizontalSpeed;
        float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;

        arrowImageTransform.rotation = Quaternion.Euler(0, 0, -angle);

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

            Destroy(gameObject);

        }
    }

}
