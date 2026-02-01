using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainScreenGimick : MonoBehaviour
{
    public GameObject[] players = new GameObject[4];
    public GameObject[] backgrounds = new GameObject[4];



    private void Awake()
    {
        int playerSelected = Random.Range(0, 4);
        int backgroundSelected = Random.Range(0, 4);

        for(int i = 0; i < players.Length; i++)
        {
            if(i == playerSelected)
                players[i].SetActive(true);
            else
                players[i].SetActive(false);

            if (i == backgroundSelected)
                backgrounds[i].SetActive(true);
            else
                backgrounds[i].SetActive(false);
        }
    }

}
