using UnityEngine;
using UnityEngine.UI;

public class Screen_Setting : MonoBehaviour
{
    GraphicRaycaster popupRaycaster;
    AudioManager audioMan;
    public InGameScreen inGameScreen;

    public Slider bgmSlider;
    public Slider sfxSlider;

    public AudioClip clickSound_1;


    private void OnEnable()
    {
        popupRaycaster = GetComponent<GraphicRaycaster>();
        popupRaycaster.enabled = true;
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

    




    public void CloseScreen()
    {
        GameManager.Inst.audioMan.PlayImportantSfx(clickSound_1);
        audioMan.SaveVolumeSetting();
        inGameScreen.CloseSettingScreen();
        popupRaycaster.enabled = false;
    }
}
