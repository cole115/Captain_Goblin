using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Area
{
    Colosseum = 1,
    Forest,
    Outpost,
    Border
}


public class StageManager : MonoBehaviour
{
    

    public Area currentArea = Area.Border;

    public int clearStage;

    public int curentPage;

    public int lastStage = 1;

    public int currentStage = 16;

    public void Initialize()
    {
        //clearStage = 0;
        currentArea = Area.Colosseum;
        currentStage = 1;
    }

    public int regionNumber()
    {
        return clearStage / 5 + 1;
    }

    // ¾À ÀÌµ¿. ·Îµù Áß¿¡´Â ·Îµù ¾ÀÀ» º¸¿©ÁÜ.
    public void  MoveScene(string nextScene, bool load)
    {
        StartCoroutine(LoadScene(nextScene));
        if(load)
        {
            SceneManager.LoadScene("LoadingScene", LoadSceneMode.Single);
        }
    }


    IEnumerator LoadScene(string scene)
    {
        yield return null;
        AsyncOperation op = SceneManager.LoadSceneAsync(scene);
        op.allowSceneActivation = false;
        float timer = 0.0f;
        while(!op.isDone)
        {
            yield return null;
            timer += Time.deltaTime;
            if(timer > 4.0f)
            {
                //Debug.Log(timer);
                op.allowSceneActivation = true;
                yield break;
            }
        }

    }

}
