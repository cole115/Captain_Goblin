using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StatSceneChanger : MonoBehaviour
{
    public Animator transition;
    public Button sceneChangeBtn;
    public AudioClip clickSound;

    bool isClicked = false;
    private float transTime =0.66f;

    private void Start()
    {
        sceneChangeBtn.onClick.AddListener(OnButtonClick);
    }
    void Update()
    {
        if (isClicked)
        {
            LoadStatScene();
            isClicked = false;
        }
        
    }

    private void OnButtonClick()
    {
        isClicked = true;
    }



    public void LoadStatScene()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        if(SceneManager.GetActiveScene().name == "Upgrade")
            StartCoroutine(LoadAltStat(SceneManager.GetActiveScene().buildIndex + 1));
        else if(SceneManager.GetActiveScene().name == "Unit")
            StartCoroutine(LoadAltStat(SceneManager.GetActiveScene().buildIndex - 1));
    }

    IEnumerator LoadAltStat(int levelIndex)
    {
        transition.SetTrigger("Start"); 


        yield return new WaitForSeconds(transTime);
        SceneManager.LoadScene(levelIndex);
    }

}
