using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoBackButtons : MonoBehaviour
{
    public AudioClip clickSound;

    public void GoBack_MainScreen()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("01.MainScreen");
    }

    public void GoBack_StageSelect()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("02.StageSelect");
    }
}
