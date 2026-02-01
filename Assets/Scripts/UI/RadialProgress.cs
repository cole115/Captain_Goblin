using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class RadialProgress : MonoBehaviour
{
    public TextMeshProUGUI ProgressIndicator;
    public Image LoadingBar;
    [SerializeField]
    private float currentValue;
    [SerializeField]
    private float speed;

    private void Awake()
    {
        Time.timeScale = 1.0f;
    }
    private void Start()
    {
        speed = 104f;
    }



    private void FixedUpdate()
    {
        if(currentValue <100)
        {
            currentValue += speed * Time.deltaTime;
            speed *= 0.98f;
            ProgressIndicator.text = ((int)currentValue).ToString() + "%";
        }
        else
        {
            ProgressIndicator.text = "100%";
        }
        
        LoadingBar.fillAmount = currentValue / 100;
    }
}
