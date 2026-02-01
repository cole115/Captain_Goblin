using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveJobBtns : MonoBehaviour
{
    public GameObject[] jobBtns;

    private void Awake()
    {
        for(int i=0; i<jobBtns.Length; i++) 
        {
            jobBtns[i].SetActive(false);
        }
    }

    public void TurnJobBtnsOn(Job job)
    {
        switch (job)
        {
            case (Job.Normal):
                jobBtns[0].SetActive(true);
                break;
            case (Job.Warrior):
                jobBtns[1].SetActive(true);
                break;
            case (Job.Archer):
                jobBtns[2].SetActive(true);
                break;
            case (Job.Magician):
                jobBtns[3].SetActive(true);
                break;
        }
            
    }
}
