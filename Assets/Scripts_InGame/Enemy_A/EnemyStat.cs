using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyStat : MonoBehaviour
{
    public EnemyUnitData enemyData;

    protected Animator animator;
    public Collider2D atkTarget;
    PlayManager playManager;

    public AnimationClip atkClip;
    public AudioClip atkAudio;
    public AudioClip atkHitAudio;

    public int attack;
    public int health;
    public float speed = 1f;
    public float attackRange;
    public float atkCoolLength = 2f;
    public int maxHealth;

    public GameObject hitEffect;

    

    int defaultMove = 1;
    protected bool isDead = false;
    protected bool isWalking;
    //public bool isAttacking = false;
    protected float atkCoolCounter;
    protected LayerMask allyLayer;



    protected virtual void OnEnable()
    {
        animator = GetComponent<Animator>();
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();

        if (enemyData != null)
        {
            health = enemyData.health;
            attack = enemyData.attack;
            speed = enemyData.speed;
            atkCoolLength = enemyData.atkCool;
            attackRange = enemyData.range;

            maxHealth = health;
        }
        //Debug.Log($"{gameObject.name} 등장");

        if (animator != null)
            animator.SetBool("IsWalking", true);
        AssignAtkInAnim();
        allyLayer = LayerMask.GetMask("Ally");
        isWalking = true;

    }

    protected virtual void Update()
    {
        if (isDead) return;

        if (health <= 0 && !isDead)
        {
            gameObject.layer = 0;
            isDead = true;
            isWalking = false;
            animator.SetTrigger("IsDead");
            DropGold();

            Destroy(gameObject, 1.2f);
        }

        if (health >= maxHealth)
            health = maxHealth;


        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position, attackRange, allyLayer);

        AttackLogic(hitAllies);

        Move();



        
        //공격 쿨
        if (atkCoolCounter > 0)
        {
            atkCoolCounter -= Time.deltaTime;
        }

        if (hitAllies.Length > 0 && atkCoolCounter <= 0)
        {
            isWalking = false;
            atkCoolCounter = atkCoolLength;
            animator.SetBool("IsWalking", false);

            animator.SetTrigger("IsAttacking");
            
        }
        else if (hitAllies.Length <= 0 && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("IsWalking", true);
        }
    }

    protected void AttackLogic(Collider2D[] targets)
    {
        if (atkTarget != null)
        {
            float distanceToTarget = (transform.position - atkTarget.transform.position).sqrMagnitude;
            if (distanceToTarget > attackRange * attackRange || !atkTarget.gameObject.activeSelf)
            {
                atkTarget = null;
            }

        }
        if (atkTarget == null && targets.Length > 0)
        {
            atkTarget = targets[Random.Range(0, targets.Length)];
        }
    }

    protected void Move()
    {
        //걷기
        if (isWalking)
            defaultMove = 1;
        else
            defaultMove = 0;

        // 이동
        transform.position -= Vector3.right * defaultMove * speed * Time.deltaTime;
    }


    protected virtual void AssignAtkInAnim()
    {
        if (atkClip != null)
        {
            atkClip.events = new AnimationEvent[0];

            // 새 이벤트 추가
            AnimationEvent animEvent = new AnimationEvent
            {
                time = 0.25f,
                functionName = "Attack"
            };
            atkClip.AddEvent(animEvent);

        }
    }

    protected virtual void Attack()
    {
        if (atkTarget != null)
        {
            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Melee, atkAudio);
            if (atkTarget.CompareTag("Player"))
            {

                Job playerJob = GameManager.Inst.upgradeMan.currentJob;
                switch (playerJob)
                {
                    case Job.Normal:
                        Player_Normal normScript = atkTarget.GetComponentInChildren<Player_Normal>();
                        if (normScript != null) { normScript.TakeDamage(attack); }
                        break;
                    case Job.Warrior:
                        Player_Warrior warrScript = atkTarget.GetComponentInChildren<Player_Warrior>();
                        if (warrScript != null) { warrScript.TakeDamage(attack); }
                        break;
                    case Job.Archer:
                        Player_Archer archScript = atkTarget.GetComponentInChildren<Player_Archer>();
                        if (archScript != null) { archScript.TakeDamage(attack); }
                        break;
                    case Job.Magician:
                        Player_Magician magiScript = atkTarget.GetComponentInChildren<Player_Magician>();
                        if (magiScript != null) { magiScript.TakeDamage(attack); }
                        break;

                }


            }
            else if (atkTarget.CompareTag("Ally"))
            {
                AllyStat allyScript = atkTarget.GetComponent<AllyStat>();
                if (allyScript != null)
                {
                    allyScript.TakeDamage(attack);
                }
            }

            Instantiate(hitEffect, atkTarget.transform.position +new Vector3(0, 0.6f, 0)+((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.Euler(0,180,0));

            
            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.MeleeHit, atkHitAudio);
        }
    }

    Coroutine shakeCoroutine;

    public void TakeDamage(int damage)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine( ShakeObject(0.2f));
        health -= damage;
    }


    public IEnumerator ShakeObject(float duration)
    {

        Vector3 oriPos = transform.position;
        float elapsed = 0f;
        while(elapsed < duration)
        {
            if (isDead) yield return null;
            Vector3 randomPos = oriPos + (Vector3)Random.insideUnitCircle * 0.1f;
            transform.position = randomPos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = oriPos;
       
    }

    protected void DropGold()
    {
        playManager.AddMoney();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}