using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_Outpost_Lift : MonoBehaviour
{
    public int heal;

    float liftTime;


    public AudioClip healSound;
    public GameObject healEffect;
    public GameObject hitEffect;

    private void OnEnable()
    {
        liftTime = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;

        Destroy(gameObject, liftTime);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameManager.Inst.audioMan.PlayUnitSfx(AttackType.Heal, healSound);
        if(collision.gameObject.layer.Equals(LayerMask.NameToLayer("Enemy")))
        {
            if (collision.CompareTag("Boss"))
            {
                IEnemyBoss bossScript = collision.GetComponentInChildren<IEnemyBoss>();
                if (bossScript != null)
                {
                    //bossScript.Health += attack;
                    Debug.Log($"{collision.gameObject.name}의 현재 체력 : {bossScript.Health}");
                    bossScript.Health = Mathf.Min(bossScript.Health + heal, bossScript.MaxHealth);
                    Debug.Log($"{collision.gameObject.name}의 체력 {heal}회복!!! 현재 체력 : {bossScript.Health}");
                }

            }
            else if (collision.CompareTag("Enemy"))
            {
                EnemyStat enemyScript = collision.GetComponent<EnemyStat>();
                if (enemyScript != null)
                {
                    //enemyScript.health += attack;
                    Debug.Log($"{collision.gameObject.name}의 현재 체력 : {enemyScript.health}");
                    enemyScript.health = Mathf.Min(enemyScript.health + heal, enemyScript.maxHealth);
                    Debug.Log($"{collision.gameObject.name}의 체력 {heal}회복!!! 현재 체력 : {enemyScript.health}");
                }
            }
            GameObject HealEffect = Instantiate(healEffect, collision.transform.position + new Vector3(0, 0.8f, 0), Quaternion.identity);
            HealEffect.transform.SetParent(collision.transform, true);

            GameObject HitEffect = Instantiate(hitEffect, collision.transform.position + new Vector3(0, 0.6f, 0), Quaternion.identity);
            HitEffect.transform.SetParent(collision.transform, true);
        }
    }
        
}
