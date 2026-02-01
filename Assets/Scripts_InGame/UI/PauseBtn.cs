using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseBtn : MonoBehaviour
{
    public InGameScreen ingameScreen;
    public AudioClip clickAudio;
    public void PauseGame()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickAudio);
        ingameScreen.OpenPauseScreen();
    }
}
