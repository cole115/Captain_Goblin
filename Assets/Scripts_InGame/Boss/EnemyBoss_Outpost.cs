using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss_Outpost : EnemyBoss_Colosseum
{
    public GameObject smiteEffect;
    public GameObject liftEffect;


    public override void Attack()
    {
        base.Attack();
        Instantiate(smiteEffect, shootPos + new Vector2(-2.4f, 0.6f), Quaternion.identity);
    }



    public override void Skill()
    {
        liftEffect.GetComponent<Boss_Outpost_Lift>().heal = attack * skillDmg / 100;
        Instantiate(liftEffect, parentTransform.position + new Vector3(0, 0.8f, 0), Quaternion.identity);
    }

}
