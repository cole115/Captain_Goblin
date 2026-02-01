using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Menu_Setting : MonoBehaviour
{
    AudioManager audioMan;

    public Slider bgmSlider;
    public Slider sfxSlider;

    private void Start()
    {
        Debug.Log("»£√‚");
        audioMan = GameManager.Inst.audioMan;

        InitSlider();
    }

    private void InitSlider()
    {
        
        audioMan.ShowVolume(bgmSlider, sfxSlider);
        bgmSlider.onValueChanged.AddListener(SetBgm);
        sfxSlider.onValueChanged.AddListener(SetSfx);
    }




    public void SetBgm(float bgm)
    {
        audioMan.SetBgmVolume(bgm);
    }

    public void SetSfx(float sfx)
    {
        audioMan.SetSfxVolume(sfx);
    }


    public void QuitSetting()
    {
        audioMan.SaveVolumeSetting();
    }

}
