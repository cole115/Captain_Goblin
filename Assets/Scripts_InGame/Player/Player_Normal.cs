using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Player_Normal : MonoBehaviour
{
    protected MainCamera mainCamera;
    PlayManager playManager;

    protected Transform parentTransform;

    protected Animator animator;
    
    [Header("Clips")]
    public AnimationClip atkClip;
    public AnimationClip skillClip_1;
    public AnimationClip skillClip_2;

    [Header("Sounds")]
    public AudioClip atkAudio;
    public AudioClip atkHitAudio;

    [HideInInspector]
    public AudioSource footStepAudioSource;


    protected LayerMask enemyLayer;

    //버튼 할당  
    private EventTrigger leftBtnTrg;
    private EventTrigger rightBtnTrg;
    private EventTrigger attackBtnTrg;
    private EventTrigger skillBtn_1Trg;
    private EventTrigger skillBtn_2Trg;

    protected bool isBtnPressed = false;

    protected ButtonCool attackBtnCool;
    protected ButtonCool skillBtn_1Cool;
    protected ButtonCool skillBtn_2Cool;

    // 체력바
    protected HpBar hpBar;


    [Header("Stat")]
    // 공통
    public int health;
    public int attack;    
    public int skill1_damage;
    public int skill2_damage;

    public int skill1_cooltime;
    public int skill2_cooltime;

    // 이동    
    protected float moveHorizontal;
    protected float moveSpeed = 3;
    private float posMin = -8.0f;
    private float posMax = 20.0f;

    // 공격
    protected float attackRange = 2.4f;
    protected float globalCoolLength = 1.0f;
    protected float globalCoolCounter = 0;

    [Header("Effects")]

    [SerializeField]
    protected GameObject hitEffect;

    // 스킬
    protected Vector2 shootPos;
    public GameObject skill1_Object;
    private float skill1_coolCounter = 0;

    public GameObject skill2_Object;
    private float skill2_coolCounter = 0;


    protected bool isDead = false;
    public bool isActing = false;

    //float invincibleCounter;

    protected virtual void OnEnable()
    {
        moveSpeed = 3;
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<MainCamera>();
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();
        footStepAudioSource = GetComponent<AudioSource>();

        parentTransform = transform.parent;
        animator = GetComponent<Animator>();
        enemyLayer = LayerMask.GetMask("Enemy");
        
        hpBar = GameObject.FindWithTag("HpBar").GetComponent<HpBar>();
        


        isActing = false;
        //isMoving = false;

        InitializeStat();

        FindButtons();
        AssignButtons();
        AssignAtkInAnim();
        AssignSkill_1InAnim();
        AssignSkill_2InAnim();
    }

    protected virtual void InitializeStat()
    {
        NormStat stat = GameManager.Inst.upgradeMan.normStat;
        health = stat.health;
        attack = stat.attack;
        skill1_damage = stat.skill1_damage;
        skill2_damage = stat.skill2_damage;
        skill1_cooltime = stat.skill1_cooltime;
        skill2_cooltime = stat.skill2_cooltime;
        Debug.Log($"{health}, {attack}, {skill1_damage},{skill2_damage},{skill1_cooltime},{skill2_cooltime}");

        hpBar.InitializeHp(health);
    }



    protected virtual void FindButtons()
    {
        GameObject attackBtn = GameObject.FindWithTag("AttackBtn");
        GameObject skillBtn_1 = GameObject.FindWithTag("SkillBtn_1");
        GameObject skillBtn_2 = GameObject.FindWithTag("SkillBtn_2");

        leftBtnTrg = GameObject.FindGameObjectWithTag("MoveLeftBtn").GetComponent<EventTrigger>(); 
        rightBtnTrg = GameObject.FindGameObjectWithTag("MoveRightBtn").GetComponent<EventTrigger>(); 
        attackBtnTrg = attackBtn.GetComponent<EventTrigger>();
        skillBtn_1Trg = skillBtn_1.GetComponent<EventTrigger>();
        skillBtn_2Trg = skillBtn_2.GetComponent<EventTrigger>();

        // 버튼 쿨타임 설정을 위해 덤으로 찾음
        attackBtnCool = attackBtn.GetComponent<ButtonCool>();
        skillBtn_1Cool = skillBtn_1.GetComponent<ButtonCool>();
        skillBtn_2Cool = skillBtn_2.GetComponent<ButtonCool>();
    }

    protected virtual void AssignButtons()
    {
        AddEvent(leftBtnTrg, EventTriggerType.PointerDown, OnLeftDown);
        AddEvent(leftBtnTrg, EventTriggerType.PointerUp, OnLeftUp);
        AddEvent(rightBtnTrg, EventTriggerType.PointerDown, OnRightDown);
        AddEvent(rightBtnTrg, EventTriggerType.PointerUp, OnRightUp);
        AddEvent(attackBtnTrg, EventTriggerType.PointerClick, OnAttackClick);
        AddEvent(skillBtn_1Trg, EventTriggerType.PointerClick, OnSkill1_Click);
        AddEvent(skillBtn_2Trg, EventTriggerType.PointerClick, OnSkill2_Click);

    }

    protected virtual void AddEvent(EventTrigger trigger, EventTriggerType eventType, System.Action<BaseEventData> callbackMethod)
    {
        EventTrigger.Entry entry = new();
        entry.eventID = eventType;
        entry.callback.AddListener((data) => callbackMethod(data));
        trigger.triggers.Add(entry);
    }



    protected virtual  void Update()
    {
        if (isDead) return;
        if (health <= 0 && !isDead)
        {
            health = 0;
            isDead = true;
            moveSpeed = 0;
            footStepAudioSource.Stop();
            StartCoroutine(IsDead());
            return;
        }


        if (globalCoolCounter > 0)
        {
            globalCoolCounter -= Time.deltaTime;
        }

        if(skill1_coolCounter >0 )
        {
            skill1_coolCounter-= Time.deltaTime;
        }
        if(skill2_coolCounter  >0 ) 
        {
            skill2_coolCounter -= Time.deltaTime;
        }


        if(!isBtnPressed && !isActing && !isDead)
        {
            moveHorizontal = Input.GetAxisRaw("Horizontal");
            if(moveHorizontal != 0)
            {
                animator.SetBool("1_Move", true);

            }
            else
            {
                animator.SetBool("1_Move", false);
                footStepAudioSource.Stop();
            }
        }


        if (Input.GetKeyDown(KeyCode.Space) && globalCoolCounter <= 0)
        {
            StartCoroutine(PerformAttack());
        }

        if (Input.GetKeyDown(KeyCode.Q) && globalCoolCounter <= 0 && skill1_coolCounter <=0)
        {
            StartCoroutine(PerformSkill_1());
        }

        if(Input.GetKeyDown(KeyCode.E) && globalCoolCounter <=0 && skill2_coolCounter <=0)
        {
            StartCoroutine(PerformSkill_2());
        }
    }


    protected virtual void FixedUpdate()
    {
        if (isActing) return;
        
        if(isDead)
        {
            footStepAudioSource.Stop();
            return;
        }


        if (moveHorizontal != 0)
        {
            if(!footStepAudioSource.isPlaying)
                footStepAudioSource.Play();
            Movement();
            ChangeDirection(moveHorizontal);
        }
        else
            footStepAudioSource.Stop();

        if (isBtnPressed)
        {
            animator.SetBool("1_Move", true);
        }
        else
        {
            animator.SetBool("1_Move", false);
        }
    }

    protected virtual void Movement()
    {
        if (isDead) return;
        Vector3 movement = new Vector3(moveHorizontal, 0, 0) * moveSpeed * Time.deltaTime;
        Vector3 newPosition = parentTransform.position + movement;
        newPosition.x = Mathf.Clamp(newPosition.x, posMin, posMax);

        parentTransform.position = newPosition;
        
    }

    protected virtual void ChangeDirection(float horizontal)
    {
        if (isActing) return;

        if (horizontal > 0)
            parentTransform.localScale = new Vector3(3, 3, 1);
        else if (horizontal < 0)
            parentTransform.localScale = new Vector3(-3, 3, 1);
    }


    
    protected virtual void OnLeftDown(BaseEventData data)
    {
        if (isDead) return;
        isBtnPressed = true;
        moveHorizontal = -1;

    }
    
    protected virtual void OnLeftUp(BaseEventData data)
    {
        isBtnPressed = false;
        moveHorizontal = 0;
    }
    
    protected virtual void OnRightDown(BaseEventData data)
    {
        if (isDead) return;
        Debug.Log("Move RIGHT");
        isBtnPressed = true;
        moveHorizontal = 1;
    }
    protected virtual void OnRightUp(BaseEventData data)
    {
        isBtnPressed = false;
        moveHorizontal = 0;
    }

    protected virtual void OnAttackClick(BaseEventData data)
    {
        if (isDead) return;

        if (globalCoolCounter <=0)
        {
            StartCoroutine(PerformAttack());
            
        }
            
    }

    protected virtual void OnSkill1_Click(BaseEventData data)
    {
        if (isDead) return;

        if (globalCoolCounter <=0 && skill1_coolCounter <=0)
        {
            StartCoroutine(PerformSkill_1());
        }
    }

    protected virtual void OnSkill2_Click(BaseEventData data)
    {
        if (isDead) return;

        if (globalCoolCounter <=0 && skill2_coolCounter <=0)
        {
            StartCoroutine(PerformSkill_2());
        }
    }


    protected virtual IEnumerator PerformAttack()
    {
        if (isActing) yield break;

        isActing = true;
        globalCoolCounter = globalCoolLength;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(globalCoolLength);
        skillBtn_2Cool.SetCool(globalCoolLength);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("2_Attack");

        

        float actionTime = atkClip.length;
        yield return new WaitForSeconds(actionTime);

        isActing = false;
    }

    protected virtual void UseAttack()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(atkAudio);

        Collider2D atkTarget = null;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(parentTransform.position, attackRange, enemyLayer);

        Debug.Log($"탐지된 오브젝트 수: {hitEnemies.Length}");
        foreach (var enemy in hitEnemies)
        {
            Debug.Log($"탐지된 적: {enemy.gameObject.name}, 레이어: {LayerMask.LayerToName(enemy.gameObject.layer)}");
        }




        if (hitEnemies.Length >0)
        {
            atkTarget = hitEnemies[Random.Range(0, hitEnemies.Length)];
        }
        
        if(atkTarget != null)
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
                Instantiate(hitEffect, atkTarget.transform.position + new Vector3(0, 0.6f, 0) + ((Vector3)Random.insideUnitCircle * 0.5f), Quaternion.identity);
            }
            
            GameManager.Inst.audioMan.PlayImportantSfx(atkHitAudio);
        }
        ChangeDirection(moveHorizontal);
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
                functionName = "UseAttack"
            };
            atkClip.AddEvent(animEvent);
        }
    }

    protected virtual IEnumerator PerformSkill_1()
    {
        if (isActing) yield break;

        isActing = true;
        globalCoolCounter = globalCoolLength;
        skill1_coolCounter = skill1_cooltime;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(skill1_cooltime);
        skillBtn_2Cool.SetCool(globalCoolLength);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("7_Skill_1");
        
        float actionTime = skillClip_1.length;

        yield return new WaitForSeconds(actionTime);

        isActing = false;

    }


    protected virtual void UseSkill_1()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill1_Object.GetComponent<Player_Normal_Dagger>().damage = attack * skill1_damage / 100;
        Instantiate(skill1_Object, shootPos, Quaternion.identity);
        
    }

    protected virtual void AssignSkill_1InAnim()
    {
        if (skillClip_1 != null) 
        {
            skillClip_1.events = new AnimationEvent[0];
            AnimationEvent animEvent = new AnimationEvent
            {
                time = 0.25f,
                functionName = "UseSkill_1"
            };
            skillClip_1.AddEvent(animEvent);
        }
    }

    protected virtual IEnumerator PerformSkill_2()
    {
        if (isActing) yield break;

        isActing = true;
        globalCoolCounter = globalCoolLength;
        skill2_coolCounter = skill2_cooltime;

        attackBtnCool.SetCool(globalCoolLength);
        skillBtn_1Cool.SetCool(globalCoolLength);
        skillBtn_2Cool.SetCool(skill2_cooltime);

        parentTransform.localScale = new Vector3(3, 3, 1);
        animator.SetTrigger("8_Skill_2");

        float actionTime = skillClip_2.length;

        yield return new WaitForSeconds(actionTime);

        isActing = false;
    }

    protected virtual void UseSkill_2()
    {
        shootPos = parentTransform.GetChild(1).transform.position;
        skill2_Object.GetComponent<Player_Normal_Bomb>().damage = attack * skill2_damage / 100;
        Instantiate(skill2_Object, shootPos - new Vector2(0,0.5f), Quaternion.identity);
    }

    protected void AssignSkill_2InAnim()
    {
        if (skillClip_2 != null)
        {
            skillClip_2.events = new AnimationEvent[0];
            AnimationEvent animEvent = new AnimationEvent
            {
                time = 0.25f,
                functionName = "UseSkill_2"
            };
            skillClip_2.AddEvent(animEvent);
        }
    }



    Coroutine shakeCoroutine;
    public virtual void TakeDamage(int damage)
    {
        if (isDead) return;
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeObject(0.2f));

        mainCamera.VibrateScreen(0.05f);
        StartCoroutine(hpBar.DamageHpBar(damage));
        health -= damage;
        Debug.Log($"현재 체력 : {health}");
    }


    public IEnumerator ShakeObject(float duration)
    {
        
        Vector3 oriPos = parentTransform.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (isDead) yield return null;
            Vector3 randomPos = oriPos + (Vector3)Random.insideUnitCircle * 0.1f;
            parentTransform.position = randomPos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        parentTransform.position = oriPos;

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
        playManager.isGameLose = true;
    }



    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        //Gizmos.DrawLine(transform.position, shootPos);
    }

}