using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InGameScreen : MonoBehaviour
{
    public GameObject screen_Win;
    public GameObject screen_Lose;
    public GameObject screen_Pause;
    public GameObject screen_Setting;
    

    public Canvas UICanvas;

    public void OpenWinScreen()
    {
        Time.timeScale = 0f;
        UICanvas.GetComponent<GraphicRaycaster>().enabled = false;
        screen_Win.SetActive(true);
        
    }
    public void OpenLoseScreen()
    {
        Time.timeScale = 0f;
        UICanvas.GetComponent<GraphicRaycaster>().enabled = false;
        screen_Lose.SetActive(true);
        
    }
    
    public void OpenPauseScreen()
    {
        Time.timeScale = 0f;
        UICanvas.GetComponent<GraphicRaycaster>().enabled = false;
        screen_Pause.SetActive(true);
        
    }

    public void ClosePauseScreen()
    {
        StartCoroutine(ClosePauseCoroutine());
        
    }

    public void OpenSettingScreen()
    {
        screen_Pause.GetComponent<Canvas>().GetComponent<GraphicRaycaster>().enabled = false;
        screen_Setting.SetActive(true);
    }

    public void CloseSettingScreen()
    {
        StartCoroutine(CloseSettingCoroutine());
       
    }


    IEnumerator ClosePauseCoroutine()
    {
        Animator anim = screen_Pause.transform.GetComponentInChildren<Animator>();          
        anim.SetTrigger("Disable");
        yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length);
        UICanvas.GetComponent<GraphicRaycaster>().enabled = true;
        Time.timeScale = 1.0f;
        screen_Pause.SetActive(false);
    }

    IEnumerator CloseSettingCoroutine()
    {
        Animator anim = screen_Setting.transform.GetComponentInChildren<Animator>();
        anim.SetTrigger("Disable");
        yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length);
        screen_Pause.GetComponent<Canvas>().GetComponent<GraphicRaycaster>().enabled = true;

        screen_Setting.SetActive(false);
    }
}
