using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEnemyBoss
{
    int Health { get; set; }
    int MaxHealth { get;}
    void SetHpBar();
    void Move();
    void Attack();
    void Skill();
    void TakeDamage(int damage);
    IEnumerator IsDead();

}