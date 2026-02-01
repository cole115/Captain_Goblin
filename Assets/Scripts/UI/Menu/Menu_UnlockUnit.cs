using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu_UnlockUnit : MonoBehaviour
{
    public int unitIndex;

    public GraphicRaycaster mainCanvasRayCaster;



    // 하이라이트 이미지
    GameObject highlight;
    float rotateSpeed = 25f;

    // 유닛 이미지
    Image unitImage;
    public Sprite[] unitSprites = new Sprite[9]; 
    
    // 언락 텍스트
    TextMeshProUGUI unlockText;


    private void OnEnable()
    {
        //unitIndex = 8;
        highlight = transform.GetChild(0).GetChild(0).gameObject;
        unitImage = transform.GetChild(0).GetChild(2).GetComponent<Image>();
        unlockText = transform.GetChild(0).GetChild(3).GetComponent<TextMeshProUGUI>();


        mainCanvasRayCaster.enabled = false;

        ChangeImage();
        ChangeText();
    }

    private void Update()
    {
        highlight.transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime);
    }



    private void ChangeImage()
    {
        Sprite sprite = unitSprites[unitIndex];
        unitImage.sprite = sprite;
        unitImage.SetNativeSize();
    }


    
    private void ChangeText()
    {
        string unitName = GameManager.Inst.unitMan.ReturnName(unitIndex);

        if (unitIndex == 4 || unitIndex == 7)
            unlockText.text = unitName + "이\n 해방되었습니다!";
        else
            unlockText.text = unitName + "가\n 해방되었습니다!";


    }


    public void ShutUnlockDown()
    {
        StartCoroutine(ClosePopup());
    }


    IEnumerator ClosePopup()
    {
        Animator anim = transform.GetChild(0).GetComponent<Animator>();
        anim.SetTrigger("Disable");
        yield return new WaitForSecondsRealtime(anim.GetCurrentAnimatorStateInfo(0).length + 0.4f);
        mainCanvasRayCaster.enabled = true;

        gameObject.SetActive(false);
    }

}
