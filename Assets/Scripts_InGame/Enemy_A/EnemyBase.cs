using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    Animator animator;
    PlayManager playManager;
    public EnemyBase_Data data;
    public AudioClip baseAttacked;
    public AudioClip baseDestroyed;

    private int stageLv;
    public int health;

   // private BossHpBar hpBar;

    bool isDestroyed = false;


    private void Awake()
    {
        gameObject.layer = 7;
        animator = GetComponent<Animator>();
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();
        //hpBar = GameObject.FindWithTag("BossHpBar").GetComponent<BossHpBar>();
    }

    public void InitBaseHp(int stage)
    {
        health = data.dataArray[stage].Hp;
        Debug.Log($"기지 체력 {health}");
    }
    
    //private void SetHpBar()
    //{
    //    hpBar.InitBossHp(health);
    //    Debug.Log($"기지 체력 바 설정 : {health}");
    //}



    Coroutine shakeCoroutine;
    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.BaseAttacked, baseAttacked);
        StartCoroutine(ShakeObject(0.2f));
        health -= damage;
        if (health <= 0)
        {
            health = 0;
            StartCoroutine(DestroyBase());

        }


    }


    public IEnumerator ShakeObject(float duration)
    {
        Vector3 oriPos = transform.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            Vector3 randomPos = oriPos + (Vector3)Random.insideUnitCircle * 0.1f;
            transform.position = randomPos;
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = oriPos;

    }




    IEnumerator DestroyBase()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(baseDestroyed);
        gameObject.layer = 0;
        isDestroyed = true;
        Debug.Log("거점이 파괴되었습니다!");
        animator.SetTrigger("Destroyed");
        yield return new WaitForSecondsRealtime(4);
        playManager.isGameWin = true;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + new Vector3(-6.0f, 2.5f, 0), 1.0f);
    }
}
