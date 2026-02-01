using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllyStat : MonoBehaviour
{
    protected Animator animator;
    public Collider2D atkTarget;
    protected PlayManager playManager;

    public AnimationClip atkClip;
    public AudioClip atkAudio;
    public AudioClip atkHitAudio;

    public int index;

    public int attack;
    public int health;
    public float speed;
    public float attackRange;
    public float atkCoolLength = 2f;

    public GameObject hitEffect;


    int defaultMove = 1;
    protected bool isDead = false;
    protected bool isWalking;
    public bool isAttacking = false;
    protected float atkCoolCounter;
    protected LayerMask enemyLayer;

    UnitManager unitMan;

    protected virtual void OnEnable()
    {
        //rb = GetComponent<Rigidbody2D>();
        //boxCollider = GetComponent<BoxCollider2D>();

        playManager = FindObjectOfType<PlayManager>();


        animator = GetComponent<Animator>();
        unitMan = GameManager.Inst.unitMan;

        if (unitMan != null)
        {
            health = unitMan.ally_hp[index];
            attack = unitMan.ally_atk[index];
            speed = unitMan.ally_spd[index];
            atkCoolLength = unitMan.ally_atkCool[index];
            attackRange = unitMan.ally_range[index];

        }
        Debug.Log($"{gameObject.name} 생성 성공! \n 체력 : {health} 공격력 : {attack} 스피드 : {speed}");



        if (animator != null)
            animator.SetBool("IsWalking", true);

        AssignAtkInAnim();
        enemyLayer = LayerMask.GetMask("Enemy");
        isWalking = true;
    }

    protected virtual void Update()
    {
        if(isDead) return;
        if (playManager.isGameLose) return;

        // 근접한 적 배열로 받기
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        AttackLogic(hitEnemies);

        Move();

        // 체력 없으면 죽음
        if (health <= 0 && !isDead)
        {
            gameObject.layer = 0;
            isDead = true;
            isWalking = false;
            animator.SetTrigger("IsDead");
            
            Destroy(gameObject, 1.2f);
        }

        //공격 쿨
        if (atkCoolCounter > 0)
        {
            atkCoolCounter -= Time.deltaTime;
        }

        if (hitEnemies.Length > 0 && atkCoolCounter <= 0)
        {
            isWalking = false;
            atkCoolCounter = atkCoolLength;
            animator.SetBool("IsWalking", false);
            animator.SetTrigger("IsAttacking");
            
        }
        else if (hitEnemies.Length <= 0 && atkCoolCounter <= 0)
        {
            isWalking = true;
            animator.SetBool("IsWalking", true);
        }
    }


    private void AttackLogic(Collider2D[] targets)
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
        transform.position += Vector3.right * defaultMove * speed * Time.deltaTime;
    }




    //// 접촉한 오브젝트의 레이어가 설정되어있지 않을 경우 에러 출력
    //private void OnTriggerEnter2D(Collider2D collision)
    //{
    //    if (collision.gameObject.layer == 0)
    //    {
    //        Debug.LogError("Error : 접촉 오브젝트의 레이어가 default로 설정되어 있습니다");
    //    }
    //}


    // attck 애니메이션에 Attack() 함수 등록
    private void AssignAtkInAnim()
    {
        if(atkClip != null)
        {
            //AnimationEvent animEvent = new();
            //animEvent.time = 0.25f;
            //animEvent.functionName = "Attack";

            //atkClip.AddEvent(animEvent);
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
        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Melee, atkAudio);
        if (atkTarget != null)
        {
            if(atkTarget.CompareTag("Base"))
            {
                EnemyBase baseScript = atkTarget.GetComponent<EnemyBase>();
                if (baseScript != null)
                {
                    baseScript.TakeDamage(attack); 
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(-6.0f, 2.5f, 0) + ((Vector3)Random.insideUnitCircle), Quaternion.identity);
            }
            else if (atkTarget.CompareTag("Boss"))
            {
                Debug.Log("보스 조우");
                IEnemyBoss bossScript = atkTarget.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    bossScript.TakeDamage(attack);
                }
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            else if (atkTarget.CompareTag("Enemy"))
            {
                EnemyStat enemyScript = atkTarget.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(attack);
                }
                Instantiate(hitEffect, atkTarget.transform.position +new Vector3(0,0.6f,0)+ ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }

            GameManager.Inst.audioMan.PlayUnitSfx(AttackType.MeleeHit, atkHitAudio);


        }
    }


    Coroutine shakeCoroutine;

    public void TakeDamage(int damage)
    {
        if(shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeObject(0.2f));
        health -= damage;
    }


    public IEnumerator ShakeObject(float duration)
    {
        Vector3 oriPos = transform.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (isDead) yield return null;
            Vector3 randomPos = oriPos + (Vector3)Random.insideUnitCircle * 0.1f;
            transform.position = randomPos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = oriPos;

    }


}