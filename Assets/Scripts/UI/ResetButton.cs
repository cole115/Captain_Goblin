using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResetButton : MonoBehaviour
{
    public GameObject resetPopup;
    public AudioClip buttonSound;

    private void Start()
    {
        resetPopup.SetActive(false);
        GetComponent<Button>().onClick.AddListener(PopResetCanvas);
    }

    public void PopResetCanvas()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(buttonSound);
        resetPopup.SetActive(true);
    }
}
