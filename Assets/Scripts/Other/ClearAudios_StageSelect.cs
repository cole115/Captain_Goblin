using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearAudios_StageSelect : MonoBehaviour
{
    private void Start()
    {
        AudioManager audioMan = GameManager.Inst.audioMan;

        if(audioMan != null )
            audioMan.ClearAllAudioObjects();
    }
}
