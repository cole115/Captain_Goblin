using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss_Colosseum : MonoBehaviour, IEnemyBoss
{
    public BossStat bossStat;

    protected BossHpBar hpBar;
    protected PlayManager playManager;
    protected MainCamera mainCamera;

    protected Transform parentTransform;
    protected Animator animator;

   

    public AnimationClip atkClip;
    public AnimationClip skillClip;

    public AudioClip atkAudio;
    public AudioClip atkHitAudio;


    protected Vector2 shootPos;
    
    
    public GameObject hitEffect;
    public GameObject skillEffect;

    [HideInInspector]
    public int MaxHealth => maxHealth;
    [HideInInspector]
    public int Health { get => health; set => health = value; }

    [Header("Status")]
    
    public int health;
    public int attack;
    public float speed;
    public int atkRange;
    public int atkCool;
    public int skillDmg;
    public int skillCount;

    protected int maxHealth;


    int defaultMove = 1;
    protected bool isDead = false;
    protected bool isWalking;
    protected float atkCoolCounter;
    protected int skillNum;
    protected LayerMask allyLayer;

    protected Vector2 detectDirection = -Vector2.right;
    protected float detectAngle = 60.0f;
    protected List<Collider2D> targetList = new();
    public Collider2D atkTarget;

    protected void OnEnable()
    {
        
        parentTransform = transform.parent;
        animator = GetComponent<Animator>();
        allyLayer = LayerMask.GetMask("Ally");
        hpBar = GameObject.FindWithTag("BossHpBar").GetComponent<BossHpBar>();
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();        
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<MainCamera>();

       

        InitializeStat();

        animator.SetBool("1_Move", true);
        AssignAtkInAnim();
        AssignSkillInAnim();
        isWalking = true;


    }

    protected virtual void InitializeStat()
    {
        health = bossStat.health;
        attack = bossStat.attack;
        speed = bossStat.speed;
        atkRange = bossStat.atkRange;
        atkCool = bossStat.atkCool;
        skillDmg = bossStat.skillDmg;
        skillCount = bossStat.skillCount;

        maxHealth = health;

        Debug.Log($"보스 등장! {health}, {attack}, {atkRange},{atkCool},{skillDmg},{skillCount}");
    }

    public void SetHpBar()
    {
        Debug.Log(hpBar);
        hpBar.InitBossHp(health);
        Debug.Log($"보스 체력 바 설정 : {health}");
    }




    protected virtual void Update()
    {
        if (isDead) return;

        if (health <= 0 && !isDead)
        {
            health = 0;
            isDead = true;
            isWalking = false;
            StartCoroutine(IsDead());
            return;
        }

        if (health >= maxHealth)
            health = maxHealth;


        targetList.Clear();
        Collider2D[] hitAllies = Physics2D.OverlapCircleAll(transform.position + new Vector3(0,0.6f,0), atkRange, allyLayer);
        foreach(Collider2D target in hitAllies)
        {
            Vector2 toTarget = (target.transform.position - transform.position).normalized;
            float angle = Vector2.Angle(detectDirection, toTarget);
            if(angle<=detectAngle/2)
            {
                targetList.Add(target);
            }
        
        }

        AttackLogic();

        Move();
        shootPos = parentTransform.GetChild(1).transform.position;



        if (atkCoolCounter >0)
        {
            atkCoolCounter -= Time.deltaTime;
        }
        if(targetList.Count >0 && atkCoolCounter<=0)
        {
            isWalking = false;
            atkCoolCounter = atkCool;
            animator.SetBool("1_Move", false);

            if(skillNum<skillCount)
            {
                animator.SetTrigger("2_Attack");
                
            }
                
            else
            {
                animator.SetTrigger("7_Skill");
                skillNum = 0;
            }

        }
        else if(targetList.Count <=0 && atkCoolCounter <=0)
        {
            isWalking = true;
            animator.SetBool("1_Move", true);
        }
    }




    public void Move()
    {
        if (isWalking)
            defaultMove = 1;
        else
            defaultMove = 0;

        parentTransform.position -= Vector3.right * defaultMove * speed * Time.deltaTime;

    }



    protected void AttackLogic()
    {
        if (atkTarget != null)
        {
            float distanceToTarget = (transform.position - atkTarget.transform.position).sqrMagnitude;
            if (distanceToTarget > atkRange * atkRange || !atkTarget.gameObject.activeSelf)
            {
                atkTarget = null;
            }

        }
        if (atkTarget == null && targetList.Count > 0)
        {
            atkTarget = targetList[Random.Range(0, targetList.Count)];
        }
    }
    



    protected void AssignAtkInAnim()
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
    public virtual void Attack()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(atkAudio);
        if (skillNum<skillCount)
         skillNum += 1;
        
        if (atkTarget != null)
        {
            
            Debug.Log($"{atkTarget}을 공격!!!");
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

            Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.Euler(0, 180, 0));

            GameManager.Inst.audioMan.PlayImportantSfx(atkHitAudio);
        
        }
    }


    public void AssignSkillInAnim()
    {
        if (skillClip != null)
        {
            skillClip.events = new AnimationEvent[0];
            AnimationEvent animEvent = new AnimationEvent
            {
                time = 0.25f,
                functionName = "Skill"
            };
            skillClip.AddEvent(animEvent);
        }
    }

    public virtual void Skill()
    {
        skillEffect.GetComponent<Boss_Colosseum_Aura>().damage = attack * skillDmg / 100;
        Instantiate(skillEffect, shootPos, Quaternion.identity);
    }


    Coroutine shakeCoroutine;

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeObject(0.2f));
        StartCoroutine(hpBar.DamageBossHpBar(damage));
        health -= damage;

    }

    public IEnumerator ShakeObject(float duration)
    {
        
        Vector3 oriPos = parentTransform.position;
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



    public IEnumerator IsDead()
    {
        animator.SetTrigger("4_Death");
        mainCamera.isGameFinished = true;
        Time.timeScale = 0.3f;
        mainCamera.TriggerCloseUp(parentTransform.position);
        yield return new WaitForSecondsRealtime(3);
        Time.timeScale = 1.0f;
        yield return new WaitForSeconds(1);
        playManager.isGameWin = true;
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position + new Vector3(0,0.6f,0), atkRange);

        // 감지 방향과 각도를 시각화
        Gizmos.color = Color.red;
        Vector3 direction = Quaternion.Euler(0, 0, -detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position + new Vector3(0, 0.6f, 0), transform.position +new Vector3(0, 0.6f, 0) + direction * atkRange);
        direction = Quaternion.Euler(0, 0, detectAngle / 2) * detectDirection;
        Gizmos.DrawLine(transform.position + new Vector3(0, 0.6f, 0), transform.position +new Vector3(0, 0.6f, 0) + direction * atkRange);
    }
}
