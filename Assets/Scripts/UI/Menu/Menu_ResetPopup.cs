using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu_ResetPopup : MonoBehaviour
{
    GameObject askPopup;
    GameObject duringReset;
    GameObject endPopup;

    public Slider bgmSlider;
    public Slider sfxSlider;

    

    public GraphicRaycaster mainRaycaster;

    public AudioClip buttonSound;

    private void OnEnable()
    {
        mainRaycaster.enabled = false;


        askPopup = transform.GetChild(1).gameObject;
        duringReset = transform.GetChild(2).gameObject;
        endPopup = transform.GetChild(3).gameObject;

        askPopup.SetActive(true);
        duringReset.SetActive(false);
        endPopup.SetActive(false);

       
    }


    public void Yes()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(buttonSound);
        StartCoroutine(StartReset());        

    }


    public void No()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(buttonSound);
        StartCoroutine(CloseResetCanvas(askPopup));
        
        
    }

    IEnumerator StartReset()
    {
        yield return StartCoroutine(ClosePopup(askPopup));
        duringReset.SetActive(true);
        GameManager.Inst.dataMan.ResetSave();
        GameManager.Inst.LoadGame();

        yield return new WaitForSeconds(4);
        duringReset.SetActive(false);
        endPopup.SetActive(true);
    }

    IEnumerator CloseResetCanvas(GameObject popup)
    {
        
        Animator anim = popup.GetComponent<Animator>();

        if(anim != null) { anim.SetTrigger("Disable"); }
        yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length + 0.1f);
        mainRaycaster.enabled = true;
        gameObject.SetActive(false);
    }

    IEnumerator ClosePopup(GameObject popup)
    {

        Animator anim = popup.GetComponent<Animator>();

        if (anim != null) { anim.SetTrigger("Disable"); }
        yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length + 0.1f);

        popup.SetActive(false);
    }



    public void CloseReset()
    {
        StartCoroutine(ReturnToMain());
    }

    IEnumerator ReturnToMain()
    {
        yield return StartCoroutine(ClosePopup(endPopup));
        SceneManager.LoadScene("01.MainScreen");
    }
}
