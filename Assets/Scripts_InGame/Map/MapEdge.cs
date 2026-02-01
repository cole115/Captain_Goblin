using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MapEdge : MonoBehaviour
{
    PlayManager playManager;
    MainCamera mainCamera;
    bool isGameOver;

    LayerMask allyLayer;
    LayerMask enemyLayer;
    LayerMask allyAttackLayer;
    LayerMask enemyAttackLayer;

    private void Awake()
    {
        playManager = GameObject.FindWithTag("PlayManager").GetComponent<PlayManager>();
        mainCamera = GameObject.FindWithTag("MainCamera").GetComponent<MainCamera>();

        allyLayer = LayerMask.NameToLayer("Ally");
        enemyLayer = LayerMask.NameToLayer("Enemy");
        allyAttackLayer = LayerMask.NameToLayer("Ally_Attack");
        enemyAttackLayer = LayerMask.NameToLayer("Enemy_Attack");
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isGameOver) return;
        
        if(collision.gameObject.CompareTag("Boss"))
        {
            StartCoroutine(GameOver(collision.gameObject));
        }
        else if (collision.gameObject.layer.Equals(allyLayer)
            || collision.gameObject.layer.Equals(enemyLayer)
            || collision.gameObject.layer.Equals(allyAttackLayer)
            || collision.gameObject.layer.Equals(enemyAttackLayer))

        {
            Destroy(collision.gameObject);
        }
            
    }


    IEnumerator GameOver(GameObject boss)
    {
        isGameOver = true;

        mainCamera.isGameFinished = true;
        Time.timeScale = 0.3f;
        mainCamera.TriggerCloseUp(boss.transform.position);
        yield return new WaitForSecondsRealtime(3);
        Time.timeScale = 1.0f;
        yield return new WaitForSeconds(1);
        playManager.isGameLose = true;
    }
}
