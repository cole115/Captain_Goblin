using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelectButtons : MonoBehaviour
{
    public AudioClip clickSound;

    public void Goto_Upgrade()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("Upgrade");
    }


    public void Goto_Unit()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound);
        SceneManager.LoadScene("Unit");
    }

}
