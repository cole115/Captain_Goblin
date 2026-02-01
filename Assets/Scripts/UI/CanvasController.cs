using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasCotroller : MonoBehaviour
{
    private void OnEnable()
    {
        SetResolution();
    }


    private void SetResolution()
    {
        CanvasSetting();
        int targetWidth = 1920;
        int targetHeight = 1080;

        int deviceHeight = Screen.height;
        int deviceWidth = Screen.width;

        Screen.SetResolution(targetWidth, (int)((float)deviceHeight / deviceWidth * targetWidth), true);
        float targetResolution = (float)targetWidth / targetHeight;
        float deviceResolution = (float)deviceWidth / deviceHeight;

        if (targetResolution < deviceResolution)
        {
            float newWidth = targetResolution / deviceResolution;
            Camera.main.rect = new Rect((1.0f - newWidth) / 2.0f, 0, newWidth, 1.0f);

        }
        else
        {
            float newHeight = deviceResolution / targetResolution;
            Camera.main.rect = new Rect(0f, (1f - newHeight) / 2f, 1f, newHeight);
        }
    }
    private void CanvasSetting()
    {
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }
    }

    //public void SetResolution()
    //{
    //    CanvasSetting();
    //    int setWidth = 1920; // 사용자 설정 너비
    //    int setHeight = 1080; // 사용자 설정 높이

    //    int deviceWidth = Screen.width; // 기기 너비 저장
    //    int deviceHeight = Screen.height; // 기기 높이 저장

    //    Screen.SetResolution(setWidth, (int)(((float)deviceHeight / deviceWidth) * setWidth), true); // SetResolution 함수 제대로 사용하기

    //    if ((float)setWidth / setHeight < (float)deviceWidth / deviceHeight) // 기기의 해상도 비가 더 큰 경우
    //    {
    //        float newWidth = ((float)setWidth / setHeight) / ((float)deviceWidth / deviceHeight); // 새로운 너비
    //        Camera.main.rect = new Rect((1f - newWidth) / 2f, 0f, newWidth, 1f); // 새로운 Rect 적용
    //    }
    //    else // 게임의 해상도 비가 더 큰 경우
    //    {
    //        float newHeight = ((float)deviceWidth / deviceHeight) / ((float)setWidth / setHeight); // 새로운 높이
    //        Camera.main.rect = new Rect(0f, (1f - newHeight) / 2f, 1f, newHeight); // 새로운 Rect 적용
    //    }
    //}

}
