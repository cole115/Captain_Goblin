using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundChange : MonoBehaviour
{
    public GameObject[] backObj;

    public void ChangeBackground(Area area)
    {
        for (int i = 0; i < backObj.Length; i++)
        {
            backObj[i].SetActive(false);


        }

        backObj[(int)area - 1].SetActive(true);
    }


}
