using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    private void OnEnable()
    {
        Animator anim = GetComponent<Animator>();
        float animTime = anim.GetCurrentAnimatorStateInfo(0).length;
        Destroy(gameObject, animTime);       
    }
}
